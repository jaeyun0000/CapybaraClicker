using System.Collections.Generic;

// 서버와 한 번에 주고받는 진행 데이터. 재화 잔액과 업그레이드 레벨을 종류 이름을 키로 담는다.
public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new Dictionary<CurrencyType, double>();
    public Dictionary<UpgradeType, int> upgrades = new Dictionary<UpgradeType, int>();
}
