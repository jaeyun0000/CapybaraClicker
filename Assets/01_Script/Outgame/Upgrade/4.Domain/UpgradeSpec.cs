using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector에서 넣고, 코드에서는 읽기만 한다.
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
}
