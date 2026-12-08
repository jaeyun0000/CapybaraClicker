using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// 출석 보상 표 AttendanceRewardTableSO가 정해 둔 규칙을 지키는지, 기획 값 에셋이 기획 표와 같은지 확인하는 테스트.
public class AttendanceRewardTableTests
{
    private const string RewardTableAssetPath = "Assets/07_Data/AttendanceRewardTable.asset";
    private const int GoldType = (int)CurrencyType.Gold;
    private const int GemType = (int)CurrencyType.Gem;
    private const int UndefinedType = 5;
    private const int NegativeType = -1;
    private const string DayRangeMessage = "일차는 1~7이어야 합니다";

    // 기획 값과 같은 기본 표: 젬 10 · 젬 20 · 골드 1,000,000 · 젬 50 · 젬 100 · 젬 500 · 젬 1,000.
    private static readonly (int Type, double Amount)[] DefaultRewards =
    {
        (GemType, 10),
        (GemType, 20),
        (GoldType, 1000000),
        (GemType, 50),
        (GemType, 100),
        (GemType, 500),
        (GemType, 1000),
    };

    private readonly List<Object> _createdObjects = new List<Object>();

    [TearDown]
    public void TearDown()
    {
        // 테스트에서 만든 테이블을 모두 지운다.
        foreach (Object created in _createdObjects)
        {
            Object.DestroyImmediate(created);
        }

        _createdObjects.Clear();
    }

    // 보상 줄 목록을 직렬화 형식(JSON)으로 바꿔 테스트용 테이블에 넣는다.
    private AttendanceRewardTableSO CreateTable(IEnumerable<(int Type, double Amount)> rewards)
    {
        List<string> rows = new List<string>();
        foreach ((int type, double amount) in rewards)
        {
            rows.Add(string.Format(CultureInfo.InvariantCulture, "{{\"_type\":{0},\"_amount\":{1}}}", type, amount));
        }

        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();
        JsonUtility.FromJsonOverwrite($"{{\"_rewards\":[{string.Join(",", rows)}]}}", table);
        _createdObjects.Add(table);
        return table;
    }

    // 기본 표를 복사하고 한 칸(일차)만 바꾼 목록을 만든다.
    private static List<(int Type, double Amount)> DefaultRewardsWith(int day, int type, double amount)
    {
        List<(int Type, double Amount)> rewards = new List<(int Type, double Amount)>(DefaultRewards);
        rewards[day - 1] = (type, amount);
        return rewards;
    }

    // 기본 표의 앞에서부터 count줄만 쓰고, 모자라면 젬 10으로 채운 목록을 만든다.
    private static List<(int Type, double Amount)> DefaultRewardsWithCount(int count)
    {
        List<(int Type, double Amount)> rewards = new List<(int Type, double Amount)>();
        for (int i = 0; i < count; i++)
        {
            rewards.Add(i < DefaultRewards.Length ? DefaultRewards[i] : (GemType, 10));
        }

        return rewards;
    }

    // 정상 1
    [Test]
    public void 일곱_줄이고_금액이_모두_0보다_크며_재화_종류가_골드나_젬이면_예외가_나지_않는다()
    {
        // 준비: 기본 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewards);

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => table.Validate());
    }

    // 정상 2
    [Test]
    public void 기본_표에서_1일차를_물으면_젬_10을_돌려준다()
    {
        // 준비: 기본 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewards);

        // 실행: 1일차 보상을 묻는다.
        Currency reward = table.GetReward(1);

        // 확인: 젬 10이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    // 정상 3
    [Test]
    public void 기본_표에서_3일차를_물으면_골드_1000000을_돌려준다()
    {
        // 준비: 기본 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewards);

        // 실행: 3일차 보상을 묻는다.
        Currency reward = table.GetReward(3);

        // 확인: 골드 1,000,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    // 정상 4
    [Test]
    public void 기획_값_에셋을_검사하면_예외가_나지_않는다()
    {
        // 준비: 기획 값 에셋을 읽는다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(RewardTableAssetPath);
        Assert.That(table, Is.Not.Null, $"에셋이 없습니다: {RewardTableAssetPath}");

        // 실행과 확인: 검사해도 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => table.Validate());
    }

    // 정상 5
    [TestCase(1, CurrencyType.Gem, 10)]
    [TestCase(3, CurrencyType.Gold, 1000000)]
    [TestCase(7, CurrencyType.Gem, 1000)]
    public void 기획_값_에셋의_일차_보상은_기획_표와_같다(int day, CurrencyType type, double amount)
    {
        // 준비: 기획 값 에셋을 읽는다.
        AttendanceRewardTableSO table = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(RewardTableAssetPath);
        Assert.That(table, Is.Not.Null, $"에셋이 없습니다: {RewardTableAssetPath}");

        // 실행: 그 일차의 보상을 묻는다.
        Currency reward = table.GetReward(day);

        // 확인: 기획 표의 값과 같아야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(type, amount)));
    }

    // 경계 1
    [Test]
    public void 기본_표에서_마지막_칸_7일차를_물으면_젬_1000을_돌려준다()
    {
        // 준비: 기본 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewards);

        // 실행: 7일차 보상을 묻는다.
        Currency reward = table.GetReward(7);

        // 확인: 젬 1,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    // 경계 2 · 3 · 4
    [TestCase(6)]
    [TestCase(8)]
    [TestCase(0)]
    public void 줄_수가_7이_아니면_7줄을_담은_예외가_난다(int count)
    {
        // 준비: 줄 수가 7이 아닌 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWithCount(count));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「7줄」이 있어야 한다.
        Assert.That(exception.Message, Does.Contain("7줄"));
    }

    // 경계 5 · 6
    [TestCase(0)]
    [TestCase(8)]
    public void 일차가_1부터_7_밖이면_범위_예외가_난다(int day)
    {
        // 준비: 기본 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewards);

        // 실행과 확인: 범위 밖 일차를 물으면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(day));
    }

    // 예외 1
    [Test]
    public void 금액이_0인_4일차가_있으면_4일차를_담은_예외가_난다()
    {
        // 준비: 4일차 금액만 0인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWith(4, GemType, 0));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「4일차」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain("4일차"));
    }

    // 예외 2
    [Test]
    public void 금액이_음수인_3일차가_있으면_3일차를_담은_예외가_난다()
    {
        // 준비: 3일차 금액만 -5인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWith(3, GoldType, -5));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「3일차」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain("3일차"));
    }

    // 예외 3 · 4
    [TestCase(UndefinedType)]
    [TestCase((int)CurrencyType.Count)]
    public void 재화_종류가_정의되지_않은_2일차가_있으면_2일차를_담은_예외가_난다(int type)
    {
        // 준비: 2일차 재화 종류만 정의되지 않은 값인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWith(2, type, 20));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「2일차」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain("2일차"));
    }

    // 예외 5
    [Test]
    public void 줄이_6개이면서_3일차_금액이_음수면_두_문제를_한_예외에_함께_담는다()
    {
        // 준비: 6줄이고 3일차 금액이 음수인 표를 만든다.
        List<(int Type, double Amount)> rewards = DefaultRewardsWithCount(6);
        rewards[2] = (GoldType, -5);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「7줄」과 「3일차」가 함께 있어야 한다.
        Assert.That(exception.Message, Does.Contain("7줄").And.Contain("3일차"));
    }

    // 경계 7
    [Test]
    public void 재화_종류가_음수인_2일차가_있으면_2일차와_재화_종류를_담은_예외가_난다()
    {
        // 준비: 2일차 재화 종류만 -1인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWith(2, NegativeType, 20));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「2일차」와 「재화 종류」가 함께 있어야 한다.
        Assert.That(exception.Message, Does.Contain("2일차").And.Contain("재화 종류"));
    }

    // 경계 8
    [Test]
    public void 금액이_NaN인_4일차가_있으면_4일차와_금액을_담은_예외가_난다()
    {
        // 준비: 4일차 금액만 NaN인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWith(4, GemType, double.NaN));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「4일차」와 「금액」이 함께 있어야 한다.
        Assert.That(exception.Message, Does.Contain("4일차").And.Contain("금액"));
    }

    // 예외 6 · 7
    [TestCase(0)]
    [TestCase(8)]
    public void 일차가_1부터_7_밖이면_일차_범위를_알리는_예외가_난다(int day)
    {
        // 준비: 기본 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewards);

        // 실행: 범위 밖 일차를 묻는다.
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(day));

        // 확인: 메시지에 「일차는 1~7이어야 합니다」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain(DayRangeMessage));
    }

    // 예외 8
    [Test]
    public void 금액이_0인_2일차와_재화_종류가_Count인_5일차가_있으면_두_일차를_한_예외에_함께_담는다()
    {
        // 준비: 2일차 금액이 0이고 5일차 재화 종류가 Count인 표를 만든다.
        List<(int Type, double Amount)> rewards = DefaultRewardsWith(2, GemType, 0);
        rewards[4] = ((int)CurrencyType.Count, 100);
        AttendanceRewardTableSO table = CreateTable(rewards);

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「2일차」와 「5일차」가 함께 있어야 한다.
        Assert.That(exception.Message, Does.Contain("2일차").And.Contain("5일차"));
    }

    // 예외 9
    [Test]
    public void 금액이_0인_4일차가_있으면_메시지에_4일차와_금액이_함께_담긴다()
    {
        // 준비: 4일차 금액만 0인 표를 만든다.
        AttendanceRewardTableSO table = CreateTable(DefaultRewardsWith(4, GemType, 0));

        // 실행: 검사한다.
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => table.Validate());

        // 확인: 메시지에 「4일차」와 「금액」이 함께 있어야 한다.
        Assert.That(exception.Message, Does.Contain("4일차").And.Contain("금액"));
    }
}
