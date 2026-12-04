// 업그레이드의 종류. 무엇을 얼마나 올리는지를 나눈다.
public enum UpgradeType
{
    // 클릭 파워를 고정값만큼 올린다.
    ClickFlat,
    // 클릭 파워를 퍼센트만큼 올린다.
    ClickPercent,
    // 자동 파워를 고정값만큼 올린다.
    AutoFlat,
    // 자동 파워를 퍼센트만큼 올린다.
    AutoPercent,
    // 클릭 파워와 자동 파워를 함께 퍼센트만큼 올린다.
    AllPercent
}
