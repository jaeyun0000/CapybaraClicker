using System;
using System.Collections.Generic;
using NUnit.Framework;

// 서버가 보낸 업그레이드 기획 값 JSON을 DTO로 읽어 기획 값으로 바꾸고, 표 전체를 검사하는지 확인한다.
public class UpgradeSpecTableDtoTests
{
    // 서버의 /tables/upgrade_spec이 돌려주는 모양 그대로다.
    private const string ServerJson = @"{""specs"":[
        {""type"":""ClickFlat"",""name"":""귤 간식"",""description_format"":""클릭 데미지 {0}"",""cost_currency"":""Gold"",""base_cost"":10,""cost_growth_rate"":1.15,""effect_per_level"":1,""max_level"":100},
        {""type"":""ClickPercent"",""name"":""온천 힐링"",""description_format"":""클릭 데미지 {0}%"",""cost_currency"":""Gold"",""base_cost"":100,""cost_growth_rate"":1.2,""effect_per_level"":5,""max_level"":50},
        {""type"":""AutoFlat"",""name"":""오리 친구"",""description_format"":""오리 친구 데미지 {0}"",""cost_currency"":""Gold"",""base_cost"":50,""cost_growth_rate"":1.18,""effect_per_level"":1,""max_level"":100},
        {""type"":""AutoPercent"",""name"":""카피바라 모자"",""description_format"":""오리 친구 데미지 {0}%"",""cost_currency"":""Gold"",""base_cost"":200,""cost_growth_rate"":1.22,""effect_per_level"":5,""max_level"":50},
        {""type"":""AllPercent"",""name"":""황금 카피바라"",""description_format"":""모든 데미지 {0}%"",""cost_currency"":""Gem"",""base_cost"":10,""cost_growth_rate"":1.5,""effect_per_level"":10,""max_level"":10}]}";

    [Test]
    public void 서버_JSON을_읽으면_다섯_줄의_기획_값이_된다()
    {
        List<UpgradeSpec> specs = UpgradeSpecTableDTO.ToSpecs(ServerJson);

        Assert.AreEqual(5, specs.Count);
        UpgradeSpec gold = specs.Find(spec => spec.Type == UpgradeType.AllPercent);
        Assert.AreEqual("황금 카피바라", gold.Name);
        Assert.AreEqual(CurrencyType.Gem, gold.CostCurrencyType);
        Assert.AreEqual(10, gold.BaseCost);
        Assert.AreEqual(1.5, gold.CostGrowthRate);
        Assert.AreEqual(10, gold.EffectPerLevel);
        Assert.AreEqual(10, gold.MaxLevel);
    }

    [Test]
    public void 서버_JSON의_표는_검사를_통과한다()
    {
        List<UpgradeSpec> specs = UpgradeSpecTableDTO.ToSpecs(ServerJson);

        Assert.DoesNotThrow(() => UpgradeSpec.ValidateTable(specs, "서버"));
    }

    [Test]
    public void 모르는_업그레이드_종류가_있으면_InvalidOperationException을_던진다()
    {
        string json = ServerJson.Replace("\"ClickFlat\"", "\"ClickBig\"");

        Assert.Throws<InvalidOperationException>(() => UpgradeSpecTableDTO.ToSpecs(json));
    }

    [Test]
    public void 비용_재화가_Count면_InvalidOperationException을_던진다()
    {
        string json = ServerJson.Replace("\"cost_currency\":\"Gem\"", "\"cost_currency\":\"Count\"");

        Assert.Throws<InvalidOperationException>(() => UpgradeSpecTableDTO.ToSpecs(json));
    }

    [Test]
    public void JSON_모양이_틀리면_InvalidOperationException을_던진다()
    {
        Assert.Throws<InvalidOperationException>(() => UpgradeSpecTableDTO.ToSpecs("{\"specs\": [1, 2"));
        Assert.Throws<InvalidOperationException>(() => UpgradeSpecTableDTO.ToSpecs("{}"));
    }

    [Test]
    public void 한_종류가_빠지면_검사에서_InvalidOperationException을_던진다()
    {
        List<UpgradeSpec> specs = UpgradeSpecTableDTO.ToSpecs(ServerJson);
        specs.RemoveAll(spec => spec.Type == UpgradeType.AutoFlat);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => UpgradeSpec.ValidateTable(specs, "서버"));
        StringAssert.Contains("AutoFlat", exception.Message);
    }

    [Test]
    public void 비용_증가율이_1이면_검사에서_InvalidOperationException을_던진다()
    {
        string json = ServerJson.Replace("\"cost_growth_rate\":1.5", "\"cost_growth_rate\":1");
        List<UpgradeSpec> specs = UpgradeSpecTableDTO.ToSpecs(json);

        Assert.Throws<InvalidOperationException>(() => UpgradeSpec.ValidateTable(specs, "서버"));
    }
}
