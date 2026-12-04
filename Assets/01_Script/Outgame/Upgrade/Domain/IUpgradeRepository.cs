// 업그레이드 레벨을 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IUpgradeRepository
{
    // 업그레이드 종류의 저장된 레벨을 돌려준다. 저장된 값이 없거나 읽을 수 없으면 0이다.
    int Load(UpgradeType type);

    // 업그레이드 하나(종류와 지금 레벨)를 저장한다.
    void Save(Upgrade upgrade);
}
