// 피버 상태를 읽기만 하는 약속. 상태를 바꾸는 일은 FeverManager만 한다.
public interface IReadOnlyFever
{
    // 피버가 아닐 때 모은 손 클릭 수(0~피버까지 클릭 수)
    int ClickCount { get; }

    // 지금 피버 중인지
    bool IsFever { get; }

    // 피버가 끝날 때까지 남은 시간(초, 0 이상). 피버가 아니면 0
    float RemainingTime { get; }

    // 게이지가 찬 정도(0~1)
    float GaugeRatio { get; }

    // 지금 대미지에 곱할 값. 피버가 아니면 1
    double DamageMultiplier { get; }
}
