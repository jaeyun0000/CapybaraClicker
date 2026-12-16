using Gpm.Ui;

// 업그레이드 목록의 한 칸에 넘겨줄 데이터. 어떤 업그레이드를 그릴지만 들고 있다.
public class UpgradeItemData : InfiniteScrollData
{
    public UpgradeType Type { get; }

    public UpgradeItemData(UpgradeType type)
    {
        Type = type;
    }
}
