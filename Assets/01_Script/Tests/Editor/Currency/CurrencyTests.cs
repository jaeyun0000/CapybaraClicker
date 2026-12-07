using System;
using NUnit.Framework;

// 재화 값 객체 Currency가 정해 둔 규칙을 지키는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 금액이_음수면_만들_수_없다()
    {
        // 실행과 확인: 음수 금액으로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency(CurrencyType.Gold, -1));
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_더해진다()
    {
        // 준비: 골드 10과 골드 5를 만든다.
        Currency left = new Currency(CurrencyType.Gold, 10);
        Currency right = new Currency(CurrencyType.Gold, 5);

        // 실행: 둘을 더한다.
        Currency result = left + right;

        // 확인: 골드 15여야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 15)));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_빠진다()
    {
        // 준비: 골드 10과 골드 3을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 10);
        Currency right = new Currency(CurrencyType.Gold, 3);

        // 실행: 10에서 3을 뺀다.
        Currency result = left - right;

        // 확인: 골드 7이어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 7)));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 골드 3과 골드 10을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 3);
        Currency right = new Currency(CurrencyType.Gold, 10);

        // 실행: 3에서 10을 뺀다.
        Currency result = left - right;

        // 확인: 음수가 아니라 골드 0이어야 한다.
        Assert.That(result, Is.EqualTo(new Currency(CurrencyType.Gold, 0)));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 골드와 젬을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 10);
        Currency gem = new Currency(CurrencyType.Gem, 10);

        // 실행과 확인: 골드에 젬을 더하면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() =>
        {
            Currency result = gold + gem;
        });
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 따로 만든 골드 10 두 개를 준비한다.
        Currency first = new Currency(CurrencyType.Gold, 10);
        Currency second = new Currency(CurrencyType.Gold, 10);

        // 실행: 둘을 == 로 비교한다.
        bool result = first == second;

        // 확인: 같은 값이어야 한다.
        Assert.That(result, Is.True);
    }
}
