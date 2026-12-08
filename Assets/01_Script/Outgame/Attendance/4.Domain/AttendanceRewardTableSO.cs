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
        // 틀린 곳을 모두 모은다.
        List<string> errors = new List<string>();

        // 줄 수가 7인지 본다.
        if (_rewards.Count != DayCount)
        {
            errors.Add($"{DayCount}줄이어야 합니다(지금 {_rewards.Count}줄)");
        }

        // 줄마다 금액과 재화 종류를 본다.
        for (int i = 0; i < _rewards.Count; i++)
        {
            AttendanceReward reward = _rewards[i];
            int day = i + 1;

            // 금액은 0보다 커야 한다(NaN도 여기서 걸린다).
            if (!(reward.Amount > 0))
            {
                errors.Add($"{day}일차: 금액은 0보다 커야 합니다(지금 값: {reward.Amount})");
            }

            // 재화 종류는 정의된 값이어야 한다(Count 제외).
            if (reward.Type < 0 || reward.Type >= CurrencyType.Count)
            {
                errors.Add($"{day}일차: 정의되지 않은 재화 종류입니다(지금 값: {(int)reward.Type})");
            }
        }

        // 틀린 곳이 있으면 에셋 이름과 함께 한 예외로 알린다.
        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"출석 보상 표 '{name}'이 잘못됐습니다.\n{string.Join("\n", errors)}");
        }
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
