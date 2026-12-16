using System.Collections.Generic;

// 재화와 업그레이드 두 약속을 함께 구현해, 두 매니저가 진행 데이터 하나를 같이 읽고 쓰게 하는 저장소.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 들고 있는 진행 데이터.
    private PlayerData _data = new PlayerData();

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        // 그 종류의 잔액을 진행 데이터에 적는다.
        _data.currencies[currency.Type] = currency.Amount;
    }

    public int Load(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void Save(Upgrade upgrade)
    {
        // 그 종류의 레벨을 진행 데이터에 적는다.
        _data.upgrades[upgrade.Type] = upgrade.Level;
    }
}
