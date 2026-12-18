using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 진행 데이터를 한 번에 받아 들고 있고, 바뀐 값을 모아 알맞은 때에 통째로 보내는 저장소의 공통 부분.
// 시작할 때 한 번에 받아 두고(실패하면 몇 번 다시 시도), 바뀐 값은 통째로 보낸다.
// 골드는 마지막 변경 3초 뒤에 보내되 계속 바뀌어도 10초는 넘기지 않고, 젬과 업그레이드는 바뀐 그 프레임에 바로 보낸다.
// 어디서 읽고 어디에 쓰는지는 물려받는 클래스가 ReadAsync와 WriteAsync로 정한다.
public abstract class PlayerDataRepositoryBase : IPlayerDataRepository
{
    // 불러오기를 다시 시도하는 횟수와 첫 대기 시간(초). 대기 시간은 시도마다 두 배가 된다(1초 → 2초 → 4초).
    private const int MaxLoadRetries = 3;
    private const float FirstRetryDelaySeconds = 1f;

    // 마지막 변경 뒤 이만큼 조용하면 보낸다(초).
    private const float SaveDelaySeconds = 3f;

    // 계속 바뀌어도 첫 변경 뒤 이만큼 지나면 보낸다(초).
    private const float MaxSaveDelaySeconds = 10f;

    // 보낼 때가 됐는지 살피는 간격(초).
    private const float SaveCheckSeconds = 0.5f;

    // 들고 있는 진행 데이터.
    private PlayerData _data = new PlayerData();

    // 아직 보내지 않은 변경이 있는지.
    private bool _isDirty;

    // 보내지 않은 변경 중 첫 변경과 마지막 변경의 시각.
    private float _firstChangeTime;
    private float _lastChangeTime;

    // 요청을 보내고 답을 기다리는 중인지. 늦게 도착한 옛 데이터가 새 데이터를 덮지 않게 한 번에 하나만 보낸다.
    private bool _isSending;

    // 저장한 진행 데이터를 JSON으로 읽어 온다. 저장한 적이 없으면 본문은 {}다.
    // 닿지 못했으면 상태 코드 0, 저장한 곳의 문제면 500번대, 다시 해도 같은 실패면 400번대를 돌려준다.
    protected abstract UniTask<ServerResponse> ReadAsync();

    // 진행 데이터 JSON을 통째로 저장한다. 실패하면 성공이 아닌 상태 코드를 돌려준다.
    protected abstract UniTask<ServerResponse> WriteAsync(string json);

    public async UniTask LoadAsync(CancellationToken cancellationToken)
    {
        // 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ReadAsync();

        // 저장한 곳에 닿지 못했거나(0) 그쪽 문제(500번대)면 기다렸다가 다시 시도한다. 400번대는 다시 해도 같으므로 하지 않는다.
        for (int retry = 1; retry <= MaxLoadRetries && !response.IsSuccess && (response.StatusCode == 0 || response.StatusCode >= 500); retry++)
        {
            float delay = FirstRetryDelaySeconds * Mathf.Pow(2f, retry - 1);
            Debug.LogWarning($"진행 데이터를 불러오지 못해 {delay}초 뒤 다시 시도합니다. ({retry}/{MaxLoadRetries}, 상태 코드: {response.StatusCode})");

            // 기다리는 사이 매니저가 사라지면 그만둔다.
            bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: cancellationToken).SuppressCancellationThrow();
            if (isCanceled)
            {
                break;
            }

            response = await ReadAsync();
        }

        // 끝내 불러오지 못하면 게임을 시작하지 않는다. 빈 데이터로 시작하면 다음 저장 때 저장한 데이터를 덮어쓴다.
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
        }

        // 받은 JSON을 진행 데이터로 바꾼다. 아직 저장한 적이 없으면 {}라서 두 딕셔너리가 비어 있을 수 있다.
        PlayerData data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? new PlayerData();
        data.currencies ??= new Dictionary<CurrencyType, double>();
        data.upgrades ??= new Dictionary<UpgradeType, int>();
        _data = data;
        _isDirty = false;
    }

    public async UniTaskVoid RunAutoSaveAsync(CancellationToken cancellationToken)
    {
        // 취소될 때까지 짧은 간격으로 보낼 때가 됐는지 살핀다.
        while (!cancellationToken.IsCancellationRequested)
        {
            bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(SaveCheckSeconds), ignoreTimeScale: true, cancellationToken: cancellationToken).SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }

            // 바뀐 값이 없으면 요청을 보내지 않는다.
            if (!_isDirty)
            {
                continue;
            }

            // 마지막 변경 뒤 3초 조용했거나, 첫 변경 뒤 10초가 지났으면 보낸다.
            float now = Time.realtimeSinceStartup;
            if (now - _lastChangeTime >= SaveDelaySeconds || now - _firstChangeTime >= MaxSaveDelaySeconds)
            {
                SendAsync().Forget();
            }
        }
    }

    public void SaveNow()
    {
        // 앱이 뒤로 가거나 꺼질 때처럼 기다릴 수 없을 때, 모아 둔 변경이 있으면 바로 보낸다.
        if (_isDirty)
        {
            SendAsync().Forget();
        }
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        // 값이 그대로면 보낼 것이 없다.
        if (_data.currencies.TryGetValue(currency.Type, out double saved) && saved == currency.Amount)
        {
            return;
        }

        // 그 종류의 잔액을 진행 데이터에 적는다.
        _data.currencies[currency.Type] = currency.Amount;
        MarkDirty();

        // 젬은 잃으면 안 되므로 바로 보내고, 골드는 자동 저장에 맡긴다.
        if (currency.Type == CurrencyType.Gem)
        {
            SendAsync().Forget();
        }
    }

    public int Load(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void Save(Upgrade upgrade)
    {
        // 레벨이 그대로면 보낼 것이 없다.
        if (_data.upgrades.TryGetValue(upgrade.Type, out int saved) && saved == upgrade.Level)
        {
            return;
        }

        // 그 종류의 레벨을 진행 데이터에 적고, 산 업그레이드는 잃으면 안 되므로 바로 보낸다.
        _data.upgrades[upgrade.Type] = upgrade.Level;
        MarkDirty();
        SendAsync().Forget();
    }

    private void MarkDirty()
    {
        // 보내지 않은 변경이 없던 상태면 지금이 첫 변경 시각이다.
        float now = Time.realtimeSinceStartup;
        if (!_isDirty)
        {
            _firstChangeTime = now;
        }

        // 보낼 것이 있다고 표시하고 마지막 변경 시각을 적는다.
        _isDirty = true;
        _lastChangeTime = now;
    }

    private async UniTask SendAsync()
    {
        // 이미 보내는 중이면 표시만 남긴다. 지금 요청이 끝나면 이어서 보낸다.
        if (_isSending)
        {
            return;
        }

        _isSending = true;

        // 보내는 동안 또 바뀌었으면 끝난 뒤 이어서 보낸다.
        while (_isDirty)
        {
            // 보내기 시작한 시점의 변경은 이번 요청에 모두 담기므로 표시를 지운다.
            _isDirty = false;

            // 진행 데이터 전체를 JSON으로 바꿔 보낸다.
            string json = JsonConvert.SerializeObject(_data);
            ServerResponse response = await WriteAsync(json);

            // 실패하면 경고를 남기고, 3초 뒤 자동 저장이 다시 보내도록 변경으로 표시한다.
            if (!response.IsSuccess)
            {
                MarkDirty();
                _firstChangeTime = _lastChangeTime;
                Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
                break;
            }
        }

        _isSending = false;
    }
}
