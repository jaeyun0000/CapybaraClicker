using System;
using System.Collections.Generic;
using UnityEngine;

// 1~7일차 출석 보상을 담고, 표가 규칙에 맞는지 검사하는 기획 값 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public void Validate()
    {
        throw new NotImplementedException();
    }

    public Currency GetReward(int day)
    {
        throw new NotImplementedException();
    }
}
