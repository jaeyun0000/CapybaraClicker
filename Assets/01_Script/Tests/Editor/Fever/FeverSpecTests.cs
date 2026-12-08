using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// 피버 기획 값 FeverSpecSO가 정해 둔 규칙을 지키는지, 기획 값 에셋이 기획과 같은지 확인하는 테스트.
public class FeverSpecTests
{
    private const string FeverSpecAssetPath = "Assets/07_Data/FeverSpec.asset";
    private const string TestAssetName = "TestFeverSpec";
    private const int DefaultClicksToFever = 30;
    private const float DefaultDuration = 10f;
    private const double DefaultDamageMultiplier = 2;
    private const string ClickKeyword = "클릭 수";
    private const string DurationKeyword = "시간";
    private const string MultiplierKeyword = "배율";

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
        spec.name = TestAssetName;
        _createdObjects.Add(spec);
        return spec;
    }

    // 정상 1
    [Test]
    public void 클릭_수_30_시간_10_배율_2이면_예외가_나지_않는다()
    {
        // 준비: 기획 값과 같은 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(DefaultClicksToFever, DefaultDuration, DefaultDamageMultiplier);

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => spec.Validate());
    }

    // 정상 2
    [Test]
    public void 기획_값_에셋을_검사하면_예외가_나지_않는다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        FeverSpecSO spec = AssetDatabase.LoadAssetAtPath<FeverSpecSO>(FeverSpecAssetPath);
        Assert.That(spec, Is.Not.Null, $"에셋이 없습니다: {FeverSpecAssetPath}");

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => spec.Validate());
    }

    // 정상 3
    [Test]
    public void 기획_값_에셋은_클릭_수_30_시간_10_배율_2다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        FeverSpecSO spec = AssetDatabase.LoadAssetAtPath<FeverSpecSO>(FeverSpecAssetPath);
        Assert.That(spec, Is.Not.Null, $"에셋이 없습니다: {FeverSpecAssetPath}");

        // 실행과 확인: 세 값이 기획과 같아야 한다.
        Assert.That(spec.ClicksToFever, Is.EqualTo(DefaultClicksToFever));
        Assert.That(spec.Duration, Is.EqualTo(DefaultDuration));
        Assert.That(spec.DamageMultiplier, Is.EqualTo(DefaultDamageMultiplier));
    }

    // 경계 1
    [Test]
    public void 클릭_수_1_시간_10_배율_2이면_예외가_나지_않는다()
    {
        // 준비: 클릭 수만 최솟값 1인 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(1, DefaultDuration, DefaultDamageMultiplier);

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => spec.Validate());
    }

    // 경계 2
    [Test]
    public void 클릭_수_30_시간_10_배율_1이면_예외가_나지_않는다()
    {
        // 준비: 배율만 최솟값 1인 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(DefaultClicksToFever, DefaultDuration, 1);

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => spec.Validate());
    }

    // 경계 3 · 예외 1
    [TestCase(0)]
    [TestCase(-1)]
    public void 클릭_수가_1_미만이면_클릭_수를_담은_예외가_난다(int clicksToFever)
    {
        // 준비: 클릭 수만 1 미만인 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(clicksToFever, DefaultDuration, DefaultDamageMultiplier);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => spec.Validate());

        // 확인: 메시지에 「클릭 수」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain(ClickKeyword));
    }

    // 경계 4 · 경계 5 · 예외 2
    [TestCase(0f)]
    [TestCase(float.NaN)]
    [TestCase(-1f)]
    public void 시간이_0보다_크지_않으면_시간을_담은_예외가_난다(float duration)
    {
        // 준비: 시간만 잘못된 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(DefaultClicksToFever, duration, DefaultDamageMultiplier);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => spec.Validate());

        // 확인: 메시지에 「시간」이 있어야 한다.
        Assert.That(exception.Message, Does.Contain(DurationKeyword));
    }

    // 경계 6 · 예외 3
    [TestCase(double.NaN)]
    [TestCase(0.5)]
    public void 배율이_1_이상이_아니면_배율을_담은_예외가_난다(double damageMultiplier)
    {
        // 준비: 배율만 잘못된 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(DefaultClicksToFever, DefaultDuration, damageMultiplier);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => spec.Validate());

        // 확인: 메시지에 「배율」이 있어야 한다.
        Assert.That(exception.Message, Does.Contain(MultiplierKeyword));
    }

    // 예외 4
    [Test]
    public void 클릭_수_0이면서_시간_마이너스1이면_두_문제를_한_예외에_함께_담는다()
    {
        // 준비: 클릭 수 0, 시간 -1인 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(0, -1f, DefaultDamageMultiplier);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => spec.Validate());

        // 확인: 메시지에 「클릭 수」와 「시간」이 함께 있어야 한다.
        Assert.That(exception.Message, Does.Contain(ClickKeyword).And.Contain(DurationKeyword));
    }

    // 예외 5
    [Test]
    public void 클릭_수_시간_배율이_모두_0이면_세_문제를_한_예외에_모두_담는다()
    {
        // 준비: 세 값이 모두 0인 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(0, 0f, 0);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => spec.Validate());

        // 확인: 메시지에 「클릭 수」, 「시간」, 「배율」이 모두 있어야 한다.
        Assert.That(exception.Message, Does.Contain(ClickKeyword).And.Contain(DurationKeyword).And.Contain(MultiplierKeyword));
    }

    // 예외 6
    [Test]
    public void 이름이_TestFeverSpec인_에셋의_클릭_수가_0이면_메시지에_에셋_이름이_담긴다()
    {
        // 준비: 이름이 TestFeverSpec이고 클릭 수가 0인 기획 값을 만든다.
        FeverSpecSO spec = CreateSpec(0, DefaultDuration, DefaultDamageMultiplier);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => spec.Validate());

        // 확인: 메시지에 에셋 이름이 있어야 한다.
        Assert.That(exception.Message, Does.Contain(TestAssetName));
    }
}
