using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 재화와 업그레이드 두 약속을 함께 구현해, 두 매니저가 진행 데이터 하나를 같이 읽고 쓰게 하는 저장소.
// 시작할 때 서버에서 한 번에 받아 두고, 바뀐 값은 서버의 /player에 통째로 보낸다.
// 골드는 5초마다 모아서 보내고(주기 저장), 젬과 업그레이드는 바뀐 그 프레임에 바로 보낸다.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private const string PlayerPath = "/player";

    // 모아 둔 변경을 서버에 보내는 간격(초).
    private const float PeriodicSaveSeconds = 5f;

    // 들고 있는 진행 데이터.
    private PlayerData _data = new PlayerData();

    // 아직 서버에 보내지 않은 변경이 있는지.
    private bool _isDirty;

    public async UniTask LoadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync(PlayerPath);

        // 불러오기에 실패하면 게임을 시작하지 않는다. 빈 데이터로 시작하면 다음 저장 때 서버의 데이터를 덮어쓴다.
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

    public async UniTaskVoid RunPeriodicSaveAsync(CancellationToken cancellationToken)
    {
        // 취소될 때까지 정해 둔 간격마다 모아 둔 변경을 보낸다.
        while (!cancellationToken.IsCancellationRequested)
        {
            bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(PeriodicSaveSeconds), cancellationToken: cancellationToken).SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }

            // 바뀐 값이 없으면 요청을 보내지 않는다.
            if (_isDirty)
            {
                SendAsync().Forget();
            }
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
        _isDirty = true;

        // 젬은 잃으면 안 되므로 바로 보내고, 골드는 다음 주기 저장에 맡긴다.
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
        _isDirty = true;
        SendAsync().Forget();
    }

    private async UniTask SendAsync()
    {
        // 보내기 시작한 시점의 변경은 이번 요청에 모두 담기므로 표시를 지운다.
        _isDirty = false;

        // 진행 데이터 전체를 JSON으로 바꿔 보낸다.
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync(PlayerPath, json);

        // 실패하면 경고를 남기고, 다음 주기 저장에서 다시 보내도록 표시를 되살린다.
        if (!response.IsSuccess)
        {
            _isDirty = true;
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
        }
    }
}
