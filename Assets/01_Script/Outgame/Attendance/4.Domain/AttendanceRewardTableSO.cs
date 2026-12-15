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
        // 표를 만들어 본다. 규칙에 맞지 않으면 에셋 이름과 함께 예외가 그대로 올라간다.
        CreateTable();
    }

    public AttendanceRewardTable CreateTable()
    {
        // Inspector에 넣은 보상 줄로 검사된 출석 보상 표를 만든다.
        return new AttendanceRewardTable(_rewards, name);
    }

    public Currency GetReward(int day)
    {
        // 일차가 1~7 밖이면 범위 예외를 던진다.
        if (day < 1 || day > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{DayCount}이어야 합니다.");
        }

        // 일차(1부터)에 맞는 줄을 재화 값으로 바꿔 돌려준다.
        AttendanceReward reward = _rewards[day - 1];
        return new Currency(reward.Type, reward.Amount);
    }
}
