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
}
