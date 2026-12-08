using System;

// 피버 기획 값을 들고, 손 클릭을 모아 피버를 시작하고, 흐른 시간으로 피버를 끝내며, 게이지 비율과 대미지 배율을 계산하는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpecSO _spec;

    public int ClickCount { get; private set; }
    public bool IsFever { get; private set; }

    // 피버가 아니면 0. 피버를 시작할 때 피버 시간으로 두고, Tick이 흐른 시간만큼 줄인다
    public float RemainingTime { get; private set; }

    // 피버 중이면 남은 시간 ÷ 피버 시간, 아니면 모은 클릭 수 ÷ 피버까지 클릭 수
    public float GaugeRatio => IsFever ? RemainingTime / _spec.Duration : (float)ClickCount / _spec.ClicksToFever;

    // 피버 중이면 기획 값의 배율, 아니면 1
    public double DamageMultiplier => IsFever ? _spec.DamageMultiplier : 1;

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
        // 피버 중이면 모으지 않는다.
        if (IsFever)
        {
            return false;
        }

        // 손 클릭을 하나 모은다.
        ClickCount++;

        // 피버까지 클릭 수에 닿으면 피버를 시작하고 남은 시간을 피버 시간으로 둔다.
        if (ClickCount >= _spec.ClicksToFever)
        {
            IsFever = true;
            RemainingTime = _spec.Duration;
        }

        return true;
    }

    public bool Tick(float deltaTime)
    {
        // 피버가 아니면 아무것도 바꾸지 않는다.
        if (!IsFever)
        {
            return false;
        }

        // 흐른 시간만큼 남은 시간을 줄인다.
        RemainingTime -= deltaTime;

        // 남은 시간이 다 되면 피버를 끝내고 처음부터 다시 모은다.
        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            ClickCount = 0;
            IsFever = false;
        }

        // 피버 중이었으면 끝나는 호출도 성공으로 알린다.
        return true;
    }
}
