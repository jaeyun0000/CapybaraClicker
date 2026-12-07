using System;
using NUnit.Framework;
using UnityEngine;

// 업그레이드 엔티티 Upgrade가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class UpgradeTests
{
    private const double BaseCost = 10;
    private const double CostGrowthRate = 1.15;
    private const double EffectPerLevel = 5;
    private const int MaxLevel = 10;

    // 기획 값은 Inspector 전용 필드라서, 직렬화 형식(JSON)으로 테스트용 기획 값 한 줄을 만든다.
    private static UpgradeSpec CreateSpec()
    {
        string json = FormattableString.Invariant(
            $"{{\"_type\":0,\"_name\":\"귤 간식\",\"_descriptionFormat\":\"클릭 데미지 {{0}}\",\"_costCurrencyType\":0,\"_baseCost\":{BaseCost},\"_costGrowthRate\":{CostGrowthRate},\"_effectPerLevel\":{EffectPerLevel},\"_maxLevel\":{MaxLevel}}}");
        return JsonUtility.FromJson<UpgradeSpec>(json);
    }

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 준비: 레벨 0의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용이어야 한다.
        Assert.That(cost, Is.EqualTo(BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 0의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 0);

        // 실행: 레벨을 하나 올리고 비용을 읽는다.
        upgrade.TryLevelUp();
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용 × 비용 증가율이어야 한다(소수 계산의 아주 작은 오차는 허용한다).
        Assert.That(cost, Is.EqualTo(BaseCost * CostGrowthRate).Within(1e-9));
    }

    [Test]
    public void 효과는_레벨당_효과_곱하기_레벨이다()
    {
        // 준비: 레벨 3의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), 3);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 3이어야 한다.
        Assert.That(effect, Is.EqualTo(EffectPerLevel * 3));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨의 업그레이드를 만든다.
        Upgrade upgrade = new Upgrade(CreateSpec(), MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 최대 레벨 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비: 기획 값을 만든다.
        UpgradeSpec spec = CreateSpec();

        // 실행과 확인: 레벨 -1로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec, -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비: 기획 값을 만든다.
        UpgradeSpec spec = CreateSpec();

        // 실행과 확인: 최대 레벨 + 1로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec, MaxLevel + 1));
    }
}
