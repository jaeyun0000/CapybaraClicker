using System;
using UnityEngine;

// 출석 보상 한 줄(재화 종류와 금액)을 Inspector에서 넣는 기획 값.
[Serializable]
public class AttendanceReward : IAttendanceRewardData
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;

    public double Amount => _amount;
}
