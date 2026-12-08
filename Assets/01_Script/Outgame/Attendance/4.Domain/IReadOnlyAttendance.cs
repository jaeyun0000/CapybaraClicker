using System;

// 출석 기록을 읽기만 하는 약속. 기록을 바꾸는 일은 AttendanceManager만 한다.
public interface IReadOnlyAttendance
{
    // 이번 바퀴에서 받은 칸 수(0~7)
    int ClaimedCount { get; }

    // 마지막 수령 날짜(날짜만). 한 번도 안 받았으면 null
    DateTime? LastClaimDate { get; }

    // 오늘 받을 수 있는지
    bool CanClaim(DateTime today);

    // 오늘 받을 칸(1~7)
    int GetTodayDay();

    // 그 일차 칸의 상태
    SlotState GetSlotState(int day, DateTime today);
}
