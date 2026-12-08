using System;

// 받은 칸 수와 마지막 수령 날짜를 들고, 오늘 날짜를 받아 받을 수 있는지·오늘 칸·칸 상태를 계산하고 수령을 기록하는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수가 0~7 밖이면 범위 예외를 던진다.
        if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{AttendanceRewardTableSO.DayCount}이어야 합니다.");
        }

        // 칸 수와 마지막 수령 날짜(날짜만)를 넣는다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 한 번도 안 받았거나 마지막 수령 날과 다른 날이면 받을 수 있다.
        return LastClaimDate == null || today.Date != LastClaimDate.Value;
    }

    public int GetTodayDay()
    {
        // 일곱 칸을 다 받았으면 1일차로 돌아가고, 아니면 다음 칸이다.
        return ClaimedCount == AttendanceRewardTableSO.DayCount ? 1 : ClaimedCount + 1;
    }

    public SlotState GetSlotState(int day, DateTime today)
    {
        // 일차가 1~7 밖이면 범위 예외를 던진다.
        if (day < 1 || day > AttendanceRewardTableSO.DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1~{AttendanceRewardTableSO.DayCount}이어야 합니다.");
        }

        // 받을 수 없는 날이면 받은 칸만 Done, 나머지는 Wait다.
        if (!CanClaim(today))
        {
            return day <= ClaimedCount ? SlotState.Done : SlotState.Wait;
        }

        // 일곱 칸을 다 받은 뒤 받을 수 있는 날이면 1일차만 Ready다.
        if (ClaimedCount == AttendanceRewardTableSO.DayCount)
        {
            return day == 1 ? SlotState.Ready : SlotState.Wait;
        }

        // 받은 칸은 Done, 오늘 받을 칸은 Ready, 나머지는 Wait다.
        if (day <= ClaimedCount)
        {
            return SlotState.Done;
        }

        return day == ClaimedCount + 1 ? SlotState.Ready : SlotState.Wait;
    }

    // 오늘 받을 수 있으면 오늘 칸을 받은 것으로 기록한다.
    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 아무것도 바꾸지 않는다.
        if (!CanClaim(today))
        {
            return false;
        }

        // 오늘 칸을 받은 칸 수로 하고, 마지막 수령 날짜를 오늘(날짜만)로 바꾼다.
        ClaimedCount = GetTodayDay();
        LastClaimDate = today.Date;
        return true;
    }
}
