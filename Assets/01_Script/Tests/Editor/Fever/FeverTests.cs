using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// 피버 엔티티 Fever가 손 클릭을 모아 게이지 비율과 대미지 배율을 바르게 계산하는지 확인하는 테스트.
public class FeverTests
{
    private const int DefaultClicksToFever = 30;
    private const float DefaultDuration = 10f;
    private const double DefaultDamageMultiplier = 2;
    private const float RatioTolerance = 1e-6f;

    private readonly List<Object> _createdObjects = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 기획 값을 모두 지운다.
        foreach (Object created in _createdObjects)
        {
            Object.DestroyImmediate(created);
        }

        _createdObjects.Clear();
    }

    // 세 값을 직렬화 형식(JSON)으로 바꿔 테스트용 기획 값에 넣는다.
    private FeverSpecSO CreateSpec(int clicksToFever, float duration, double damageMultiplier)
    {
        string json = string.Format(
            CultureInfo.InvariantCulture,
            "{{\"_clicksToFever\":{0},\"_duration\":{1},\"_damageMultiplier\":{2}}}",
            clicksToFever,
            duration,
            damageMultiplier);

        FeverSpecSO spec = ScriptableObject.CreateInstance<FeverSpecSO>();
        JsonUtility.FromJsonOverwrite(json, spec);
        _createdObjects.Add(spec);
        return spec;
    }

    // 기획 값과 같은 기획 값(클릭 수 30, 시간 10, 배율 2)으로 Fever를 만든다.
    private Fever CreateDefaultFever()
    {
        return new Fever(CreateSpec(DefaultClicksToFever, DefaultDuration, DefaultDamageMultiplier));
    }

    // 정상 4
    [Test]
    public void 새로_만들면_클릭_수_0_게이지_0_피버_아님_배율_1이다()
    {
        // 준비와 실행: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 확인: 처음 상태여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(0));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
        Assert.That(fever.IsFever, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    // 정상 5
    [Test]
    public void 새_Fever에서_1번_모으면_true를_돌려주고_클릭_수_1_게이지_30분의_1이다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 1번 모은다.
        bool added = fever.AddClick();

        // 확인: 성공하고 클릭 수 1, 게이지 1/30이어야 한다.
        Assert.That(added, Is.True);
        Assert.That(fever.ClickCount, Is.EqualTo(1));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / DefaultClicksToFever).Within(RatioTolerance));
    }

    // 정상 6
    [Test]
    public void 새_Fever에서_15번_모으면_클릭_수_15_게이지_0점5다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 15번 모은다.
        for (int i = 0; i < 15; i++)
        {
            fever.AddClick();
        }

        // 확인: 클릭 수 15, 게이지 0.5여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(15));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(RatioTolerance));
    }

    // 정상 7
    [Test]
    public void 클릭_수_10인_기획_값에서_5번_모으면_게이지_0점5다()
    {
        // 준비: 클릭 수 10인 기획 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec(10, DefaultDuration, DefaultDamageMultiplier));

        // 실행: 5번 모은다.
        for (int i = 0; i < 5; i++)
        {
            fever.AddClick();
        }

        // 확인: 게이지 0.5여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(RatioTolerance));
    }

    // 경계 7
    [Test]
    public void 새_Fever에서_29번_모으면_모두_true이고_클릭_수_29_게이지_30분의_29_피버_아님_배율_1이다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 29번 모으고 성공한 횟수를 센다.
        int addedCount = 0;
        for (int i = 0; i < 29; i++)
        {
            if (fever.AddClick())
            {
                addedCount++;
            }
        }

        // 확인: 29번 모두 성공하고, 피버 직전 상태여야 한다.
        Assert.That(addedCount, Is.EqualTo(29));
        Assert.That(fever.ClickCount, Is.EqualTo(29));
        Assert.That(fever.GaugeRatio, Is.EqualTo(29f / DefaultClicksToFever).Within(RatioTolerance));
        Assert.That(fever.IsFever, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    // 경계 8
    [Test]
    public void 배율_3인_기획_값에서_피버가_아니면_배율은_1이다()
    {
        // 준비: 배율 3인 기획 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec(DefaultClicksToFever, DefaultDuration, 3));

        // 실행: 5번 모은다.
        for (int i = 0; i < 5; i++)
        {
            fever.AddClick();
        }

        // 확인: 피버가 아니므로 배율은 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    // 예외 7
    [Test]
    public void 기획_값이_null이면_ArgumentNullException이_난다()
    {
        // 실행과 확인: 기획 값 없이 만들면 ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    // Fever에서 손 클릭을 count번 모은다.
    private void AddClicks(Fever fever, int count)
    {
        for (int i = 0; i < count; i++)
        {
            fever.AddClick();
        }
    }

    // 이슈 2 정상 1
    [Test]
    public void 손_클릭을_29번_모은_Fever에서_30번째를_모으면_true를_돌려주고_피버다()
    {
        // 준비: 29번 모은 Fever를 만든다.
        Fever fever = CreateDefaultFever();
        AddClicks(fever, DefaultClicksToFever - 1);

        // 실행: 30번째를 모은다.
        bool added = fever.AddClick();

        // 확인: 성공하고 피버여야 한다.
        Assert.That(added, Is.True);
        Assert.That(fever.IsFever, Is.True);
    }

    // 이슈 2 정상 2
    [Test]
    public void 손_클릭을_30번_모으면_남은_시간은_10이다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 남은 시간은 피버 시간 10이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(DefaultDuration).Within(RatioTolerance));
    }

    // 이슈 2 정상 3
    [Test]
    public void 손_클릭을_30번_모으면_게이지는_1이다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 게이지는 가득(1)이어야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f).Within(RatioTolerance));
    }

    // 이슈 2 정상 4
    [Test]
    public void 손_클릭을_30번_모으면_배율은_2다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 배율은 기획 값 2여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DefaultDamageMultiplier));
    }

    // 이슈 2 정상 5
    [Test]
    public void 배율_3인_기획_값에서_30번_모으면_배율은_3이다()
    {
        // 준비: 배율 3인 기획 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec(DefaultClicksToFever, DefaultDuration, 3));

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 배율은 기획 값 3이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(3));
    }

    // 이슈 2 정상 6
    [Test]
    public void 시간_5인_기획_값에서_30번_모으면_남은_시간_5_게이지_1이다()
    {
        // 준비: 시간 5인 기획 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec(DefaultClicksToFever, 5f, DefaultDamageMultiplier));

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 남은 시간은 기획 값 5, 게이지는 1이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(5f).Within(RatioTolerance));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f).Within(RatioTolerance));
    }

    // 이슈 2 경계 1
    [Test]
    public void 손_클릭을_29번_모은_Fever면_배율_1이고_피버가_아니다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 29번 모은다.
        AddClicks(fever, DefaultClicksToFever - 1);

        // 확인: 피버 직전이므로 배율 1, 피버 아님이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
        Assert.That(fever.IsFever, Is.False);
    }

    // 이슈 2 경계 2
    [Test]
    public void 새_Fever와_29번_모은_Fever는_남은_시간이_0이다()
    {
        // 준비: 새 Fever와 29번 모은 Fever를 만든다.
        Fever newFever = CreateDefaultFever();
        Fever almostFever = CreateDefaultFever();

        // 실행: 하나만 29번 모은다.
        AddClicks(almostFever, DefaultClicksToFever - 1);

        // 확인: 둘 다 피버가 아니므로 남은 시간은 0이어야 한다.
        Assert.That(newFever.RemainingTime, Is.EqualTo(0f));
        Assert.That(almostFever.RemainingTime, Is.EqualTo(0f));
    }

    // 이슈 2 경계 3
    [Test]
    public void 클릭_수_1인_기획_값에서_1번_모으면_true이고_피버_배율_2다()
    {
        // 준비: 클릭 수 1인 기획 값으로 Fever를 만든다.
        Fever fever = new Fever(CreateSpec(1, DefaultDuration, DefaultDamageMultiplier));

        // 실행: 1번 모은다.
        bool added = fever.AddClick();

        // 확인: 성공하고 피버, 배율 2여야 한다.
        Assert.That(added, Is.True);
        Assert.That(fever.IsFever, Is.True);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DefaultDamageMultiplier));
    }

    // 이슈 2 경계 4
    [Test]
    public void 손_클릭_30번째로_피버가_시작되면_클릭_수는_30이다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 피버 중에는 클릭 수를 되돌리지 않아 30이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(DefaultClicksToFever));
    }

    // 이슈 2 예외 1
    [Test]
    public void 피버가_막_시작된_Fever에서_5번_더_모으면_모두_false다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateDefaultFever();
        AddClicks(fever, DefaultClicksToFever);

        // 실행: 5번 더 모으고 성공한 횟수를 센다.
        int addedCount = 0;
        for (int i = 0; i < 5; i++)
        {
            if (fever.AddClick())
            {
                addedCount++;
            }
        }

        // 확인: 5번 모두 실패해야 한다.
        Assert.That(addedCount, Is.EqualTo(0));
    }

    // 이슈 2 예외 2
    [Test]
    public void 피버가_막_시작된_Fever에서_5번_더_모아도_상태는_그대로다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateDefaultFever();
        AddClicks(fever, DefaultClicksToFever);

        // 실행: 5번 더 모은다.
        AddClicks(fever, 5);

        // 확인: 클릭 수, 남은 시간, 게이지, 피버, 배율이 그대로여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(DefaultClicksToFever));
        Assert.That(fever.RemainingTime, Is.EqualTo(DefaultDuration).Within(RatioTolerance));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f).Within(RatioTolerance));
        Assert.That(fever.IsFever, Is.True);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DefaultDamageMultiplier));
    }

    // 기본 기획 값으로 피버가 막 시작된 Fever를 만든다.
    private Fever CreateStartedFever()
    {
        Fever fever = CreateDefaultFever();
        AddClicks(fever, DefaultClicksToFever);
        return fever;
    }

    // 피버가 막 시작된 Fever에서 4초, 6초를 흘려 피버가 끝난 Fever를 만든다.
    private Fever CreateEndedFever()
    {
        Fever fever = CreateStartedFever();
        fever.Tick(4f);
        fever.Tick(6f);
        return fever;
    }

    // 이슈 3 정상 1
    [Test]
    public void 피버가_막_시작된_Fever에서_Tick_4를_부르면_true를_돌려준다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateStartedFever();

        // 실행: 4초 흘린다.
        bool ticked = fever.Tick(4f);

        // 확인: 성공해야 한다.
        Assert.That(ticked, Is.True);
    }

    // 이슈 3 정상 2
    [Test]
    public void 피버가_막_시작된_Fever에서_4초_흐르면_남은_시간_6_게이지_0점6이다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateStartedFever();

        // 실행: 4초 흘린다.
        fever.Tick(4f);

        // 확인: 남은 시간 6, 게이지 0.6이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(6f).Within(RatioTolerance));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.6f).Within(RatioTolerance));
    }

    // 이슈 3 정상 3
    [Test]
    public void 피버가_막_시작된_Fever에서_4초_흐르면_피버이고_배율_2다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateStartedFever();

        // 실행: 4초 흘린다.
        fever.Tick(4f);

        // 확인: 아직 피버이고 배율 2여야 한다.
        Assert.That(fever.IsFever, Is.True);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(DefaultDamageMultiplier));
    }

    // 이슈 3 정상 4
    [Test]
    public void 피버가_막_시작된_Fever에서_4초_이어서_6초_흐르면_피버가_끝나고_모두_처음_값이다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateStartedFever();

        // 실행: 4초, 이어서 6초 흘린다.
        fever.Tick(4f);
        fever.Tick(6f);

        // 확인: 피버가 끝나고 남은 시간 0, 클릭 수 0, 게이지 0, 배율 1이어야 한다.
        Assert.That(fever.IsFever, Is.False);
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
        Assert.That(fever.ClickCount, Is.EqualTo(0));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    // 이슈 3 정상 5
    [Test]
    public void 피버가_끝난_Fever에서_1번_모으면_true를_돌려주고_클릭_수_1_게이지_30분의_1이다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateEndedFever();

        // 실행: 1번 모은다.
        bool added = fever.AddClick();

        // 확인: 성공하고 클릭 수 1, 게이지 1/30이어야 한다.
        Assert.That(added, Is.True);
        Assert.That(fever.ClickCount, Is.EqualTo(1));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f / DefaultClicksToFever).Within(RatioTolerance));
    }

    // 이슈 3 정상 6
    [Test]
    public void 피버가_끝난_Fever에서_30번_모으면_피버이고_남은_시간_10이다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateEndedFever();

        // 실행: 30번 모은다.
        AddClicks(fever, DefaultClicksToFever);

        // 확인: 다시 피버가 시작되고 남은 시간 10이어야 한다.
        Assert.That(fever.IsFever, Is.True);
        Assert.That(fever.RemainingTime, Is.EqualTo(DefaultDuration).Within(RatioTolerance));
    }

    // 이슈 3 정상 7
    [Test]
    public void 시간_5인_기획_값으로_피버를_시작하고_2초_흐르면_남은_시간_3_게이지_0점6이다()
    {
        // 준비: 시간 5인 기획 값으로 피버를 시작한다.
        Fever fever = new Fever(CreateSpec(DefaultClicksToFever, 5f, DefaultDamageMultiplier));
        AddClicks(fever, DefaultClicksToFever);

        // 실행: 2초 흘린다.
        fever.Tick(2f);

        // 확인: 남은 시간 3, 게이지 0.6이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(3f).Within(RatioTolerance));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.6f).Within(RatioTolerance));
    }

    // 이슈 3 경계 1
    [Test]
    public void 피버가_막_시작된_Fever에서_Tick_4_뒤_남은_시간과_같은_Tick_6도_true를_돌려준다()
    {
        // 준비: 피버가 막 시작된 Fever에서 4초 흘린다.
        Fever fever = CreateStartedFever();
        fever.Tick(4f);

        // 실행: 남은 시간과 같은 6초 흘린다.
        bool ticked = fever.Tick(6f);

        // 확인: 피버가 끝나는 호출도 성공해야 한다.
        Assert.That(ticked, Is.True);
    }

    // 이슈 3 경계 2
    [Test]
    public void 피버가_막_시작된_Fever에서_한_번에_Tick_12를_부르면_true이고_피버_끝_남은_시간_0이다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateStartedFever();

        // 실행: 한 번에 12초 흘린다.
        bool ticked = fever.Tick(12f);

        // 확인: 성공하고 피버가 끝나며 남은 시간은 0 아래로 내려가지 않아야 한다.
        Assert.That(ticked, Is.True);
        Assert.That(fever.IsFever, Is.False);
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    // 이슈 3 경계 3
    [Test]
    public void 피버가_막_시작된_Fever에서_Tick_0을_부르면_true이고_남은_시간_10_피버_그대로다()
    {
        // 준비: 피버가 막 시작된 Fever를 만든다.
        Fever fever = CreateStartedFever();

        // 실행: 0초 흘린다.
        bool ticked = fever.Tick(0f);

        // 확인: 성공하고 남은 시간 10, 피버 그대로여야 한다.
        Assert.That(ticked, Is.True);
        Assert.That(fever.RemainingTime, Is.EqualTo(DefaultDuration).Within(RatioTolerance));
        Assert.That(fever.IsFever, Is.True);
    }

    // 이슈 3 경계 4
    [Test]
    public void 피버가_끝난_Fever에서_29번_모으면_클릭_수_29_피버_아님_배율_1이다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateEndedFever();

        // 실행: 29번 모은다.
        AddClicks(fever, DefaultClicksToFever - 1);

        // 확인: 0부터 다시 모아 클릭 수 29, 피버 아님, 배율 1이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(DefaultClicksToFever - 1));
        Assert.That(fever.IsFever, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    // 이슈 3 예외 1
    [Test]
    public void 손_클릭을_15번_모은_Fever에서_Tick_5를_부르면_false를_돌려준다()
    {
        // 준비: 15번 모은 Fever를 만든다.
        Fever fever = CreateDefaultFever();
        AddClicks(fever, 15);

        // 실행: 5초 흘린다.
        bool ticked = fever.Tick(5f);

        // 확인: 피버가 아니므로 실패해야 한다.
        Assert.That(ticked, Is.False);
    }

    // 이슈 3 예외 2
    [Test]
    public void 손_클릭을_15번_모은_Fever에서_5초_흘러도_상태는_그대로다()
    {
        // 준비: 15번 모은 Fever를 만든다.
        Fever fever = CreateDefaultFever();
        AddClicks(fever, 15);

        // 실행: 5초 흘린다.
        fever.Tick(5f);

        // 확인: 클릭 수 15, 게이지 0.5, 피버 아님, 남은 시간 0 그대로여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(15));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(RatioTolerance));
        Assert.That(fever.IsFever, Is.False);
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    // 이슈 3 예외 3
    [Test]
    public void 새_Fever에서_Tick_5를_부르면_false이고_상태는_그대로다()
    {
        // 준비: 새 Fever를 만든다.
        Fever fever = CreateDefaultFever();

        // 실행: 5초 흘린다.
        bool ticked = fever.Tick(5f);

        // 확인: 실패하고 클릭 수 0, 게이지 0, 남은 시간 0 그대로여야 한다.
        Assert.That(ticked, Is.False);
        Assert.That(fever.ClickCount, Is.EqualTo(0));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    // 이슈 3 예외 4
    [Test]
    public void 피버가_끝난_Fever에서_Tick_3을_부르면_false이고_상태는_그대로다()
    {
        // 준비: 피버가 끝난 Fever를 만든다.
        Fever fever = CreateEndedFever();

        // 실행: 3초 흘린다.
        bool ticked = fever.Tick(3f);

        // 확인: 실패하고 클릭 수 0, 남은 시간 0, 피버 아님 그대로여야 한다.
        Assert.That(ticked, Is.False);
        Assert.That(fever.ClickCount, Is.EqualTo(0));
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
        Assert.That(fever.IsFever, Is.False);
    }
}
