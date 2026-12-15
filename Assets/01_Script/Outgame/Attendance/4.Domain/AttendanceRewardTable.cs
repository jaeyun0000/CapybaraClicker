using System;
using System.Collections.Generic;

// 1~7일차 출석 보상을 검사해 들고, 일차별 보상을 재화 값으로 돌려주는 표. SO에서 왔는지 서버에서 왔는지는 모른다.
public class AttendanceRewardTable
{
    private readonly List<Currency> _rewards = new List<Currency>();

    public AttendanceRewardTable(IReadOnlyList<IAttendanceRewardData> rewards, string sourceName)
    {
        // 보상 목록이 없으면 표를 만들 수 없다.
        if (rewards == null)
        {
            throw new ArgumentNullException(nameof(rewards), "출석 보상 목록이 없습니다.");
        }

        // 틀린 곳을 모두 모은다.
        List<string> errors = new List<string>();

        // 줄 수가 7인지 본다.
        if (rewards.Count != AttendanceRewardTableSO.DayCount)
        {
            errors.Add($"{AttendanceRewardTableSO.DayCount}줄이어야 합니다(지금 {rewards.Count}줄)");
        }

        // 줄마다 금액과 재화 종류를 보고, 맞는 줄은 재화 값으로 바꿔 둔다.
        for (int i = 0; i < rewards.Count; i++)
        {
            IAttendanceRewardData reward = rewards[i];
            int day = i + 1;
            bool isValid = true;

            // 금액은 0보다 커야 한다(NaN도 여기서 걸린다).
            if (!(reward.Amount > 0))
            {
                errors.Add($"{day}일차: 금액은 0보다 커야 합니다(지금 값: {reward.Amount})");
                isValid = false;
            }

            // 재화 종류는 정의된 값이어야 한다(Count 제외).
            if (reward.Type < 0 || reward.Type >= CurrencyType.Count)
            {
                errors.Add($"{day}일차: 정의되지 않은 재화 종류입니다(지금 값: {(int)reward.Type})");
                isValid = false;
            }

            if (isValid)
            {
                _rewards.Add(new Currency(reward.Type, reward.Amount));
            }
        }

        // 틀린 곳이 있으면 출처 이름과 함께 한 예외로 알린다.
        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"출석 보상 표 '{sourceName}'이 잘못됐습니다.\n{string.Join("\n", errors)}");
        }
    }

    public Currency GetReward(int day)
    {
        // 일차가 1~7 밖이면 범위 예외를 던진다.
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{AttendanceRewardTableSO.DayCount}이어야 합니다.");
        }

        // 일차(1부터)에 맞는 보상을 돌려준다.
        return _rewards[day - 1];
    }
}
