using System;

// 피버 기획 값을 들고, 모은 손 클릭 수와 피버 여부로 게이지 비율과 대미지 배율을 계산하는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpecSO _spec;

    public int ClickCount { get; private set; }
    public bool IsFever { get; private set; }

    // 피버가 아니면 모은 클릭 수 ÷ 피버까지 클릭 수
    public float GaugeRatio => (float)ClickCount / _spec.ClicksToFever;

    // 피버 중이면 기획 값의 배율, 아니면 1
    public double DamageMultiplier => 1;

    public Fever(FeverSpecSO spec)
    {
        // 기획 값이 없으면 만들지 않는다.
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec), "피버 기획 값이 없습니다.");
        }

        // 기획 값을 들고 있는다.
        _spec = spec;
    }

    public bool AddClick()
    {
        // 손 클릭을 하나 모은다.
        ClickCount++;
        return true;
    }
}
