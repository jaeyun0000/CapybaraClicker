using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector나 서버의 기획 값 표에서 넣고, 코드에서는 읽기만 한다.
[Serializable]
public class UpgradeSpec
{
    [Header("종류와 표시")]
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [Tooltip("{0} 자리에 효과 값이 들어간다. 예: 클릭 대미지 +{0}")]
    [SerializeField] private string _descriptionFormat;

    [Header("비용")]
    [SerializeField] private CurrencyType _costCurrencyType = CurrencyType.Gold;
    [SerializeField] private double _baseCost;
    [Tooltip("레벨이 하나 오를 때마다 비용에 곱하는 값. 예: 1.15")]
    [SerializeField] private double _costGrowthRate = 1;

    [Header("효과")]
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    public UpgradeType Type => _type;

    public string Name => _name;

    public string DescriptionFormat => _descriptionFormat;

    public CurrencyType CostCurrencyType => _costCurrencyType;

    public double BaseCost => _baseCost;

    public double CostGrowthRate => _costGrowthRate;

    public double EffectPerLevel => _effectPerLevel;

    public int MaxLevel => _maxLevel;

    // Inspector에서 새 줄을 만들 때 쓴다.
    public UpgradeSpec()
    {
    }

    // 서버에서 받은 기획 값으로 한 줄을 만든다.
    public UpgradeSpec(UpgradeType type, string name, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    // 기획 값 표 전체를 검사한다. 종류마다 한 줄씩이고 줄마다 값이 맞아야 한다. 틀리면 InvalidOperationException으로 알린다.
    public static void ValidateTable(IReadOnlyList<UpgradeSpec> specs, string sourceName)
    {
        // 표가 없으면 업그레이드를 만들 수 없다.
        if (specs == null)
        {
            throw new InvalidOperationException($"{sourceName}: 업그레이드 기획 값 표가 없습니다.");
        }

        // 종류마다 표에 몇 번 나오는지 센다.
        Dictionary<UpgradeType, int> counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in specs)
        {
            if (spec == null)
            {
                throw new InvalidOperationException($"{sourceName}: 비어 있는 줄이 있습니다.");
            }

            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다.
        List<string> missing = new List<string>();
        List<string> duplicated = new List<string>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type.ToString());
            }
            else if (count > 1)
            {
                duplicated.Add($"{type}({count}번)");
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 문제인지 적어 알린다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"{sourceName}: 업그레이드 종류마다 한 줄씩 있어야 합니다. " +
                $"빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }

        // 줄마다 0레벨 업그레이드를 만들어 본다. 비용·효과·최대 레벨이 틀리면 Upgrade가 알린다.
        foreach (UpgradeSpec spec in specs)
        {
            try
            {
                _ = new Upgrade(spec, 0);
            }
            catch (ArgumentException exception)
            {
                throw new InvalidOperationException($"{sourceName}: {exception.Message}", exception);
            }
        }
    }
}
