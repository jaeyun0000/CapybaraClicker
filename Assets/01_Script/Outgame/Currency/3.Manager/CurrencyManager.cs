using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 로그인한 계정의 재화 종류별 잔액을 배열 하나에 들고 더하기와 빼기를 맡는 싱글톤 클래스.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private const string LoginSceneName = "LoginScene";

    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 잔액을 저장하고 불러오는 저장소.
    private ICurrencyRepository _repository;

    // 잔액이 바뀔 때마다 바뀐 뒤의 잔액을 담아 한 번 호출되는 이벤트.
    public event Action<Currency> OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인한 계정의 이메일을 읽는다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        // 로그인하지 않았으면 0으로 채워 두고(씬이 바뀌기 전 UI가 값을 읽는다) 경고를 남긴 뒤 LoginScene을 연다.
        if (email == null)
        {
            for (int i = 0; i < _balances.Length; i++)
            {
                _balances[i] = new Currency((CurrencyType)i, 0);
            }

            Debug.LogWarning($"{name}: 로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인 화면에서 서버로부터 받아 둔 진행 데이터 저장소를 쓴다.
        _repository = PlayerDataManager.Instance.CurrencyRepository;

        // 재화 종류마다 저장소에서 잔액을 불러와 배열에 넣는다.
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public Currency Get(CurrencyType type)
    {
        // 해당 종류의 잔액을 돌려준다.
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 아무것도 하지 않는다.
        if (amount.IsZero)
        {
            return;
        }

        // 해당 종류의 잔액을 더한다.
        int index = (int)amount.Type;
        _balances[index] += amount;

        // 바뀐 종류의 잔액만 저장한다(로그인 전이라 저장소가 없으면 저장하지 않는다).
        _repository?.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);
    }

    public bool TrySpend(Currency amount)
    {
        // 0이면 뺄 것이 없으므로 실패로 돌려준다.
        if (amount.IsZero)
        {
            return false;
        }

        // 잔액이 모자라면 빼지 않고 실패로 돌려준다.
        int index = (int)amount.Type;
        if (_balances[index] < amount)
        {
            return false;
        }

        // 해당 종류의 잔액을 뺀다.
        _balances[index] -= amount;

        // 바뀐 종류의 잔액만 저장한다(로그인 전이라 저장소가 없으면 저장하지 않는다).
        _repository?.Save(_balances[index]);

        // 바뀐 뒤의 잔액을 구독자에게 알린다.
        OnCurrencyChanged?.Invoke(_balances[index]);

        return true;
    }
}
