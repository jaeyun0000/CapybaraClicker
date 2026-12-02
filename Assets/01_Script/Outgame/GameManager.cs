using UnityEngine;

// 클릭 파워와 자동 파워를 들고 있는 게임 관리자.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    // 골드를 더한다.
    public void AddGold(double amount)
    {
        // 음수는 받지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 골드를 늘린다.
        _gold += amount;

        Debug.Log($"Gold: {_gold}");
    }

    // 젬을 더한다.
    public void AddGem(double amount)
    {
        // 음수는 받지 않는다.
        if (amount <= 0)
        {
            return;
        }

        // 젬을 늘린다.
        _gem += amount;
    }
}
