using System;
using NUnit.Framework;

// 출석 엔티티 Attendance가 받은 칸 수와 마지막 수령 날짜로 받을 수 있는지·오늘 칸·칸 상태를 바르게 계산하는지 확인하는 테스트.
public class AttendanceTests
{
    private const int Year = 2026;
    private const int Month = 12;
    private const int DayCount = 7;
    private const string ClaimedCountRangeMessage = "받은 칸 수는 0~7이어야 합니다";
    private const string DayRangeMessage = "일차는 1~7이어야 합니다";

    // 2026년 12월의 날짜를 만든다.
    private static DateTime December(int day, int hour = 0, int minute = 0)
    {
        return new DateTime(Year, Month, day, hour, minute, 0);
    }

    // 1~7일차의 칸 상태를 모두 읽는다.
    private static SlotState[] GetAllSlotStates(Attendance attendance, DateTime today)
    {
        SlotState[] states = new SlotState[DayCount];
        for (int day = 1; day <= DayCount; day++)
        {
            states[day - 1] = attendance.GetSlotState(day, today);
        }

        return states;
    }

    // 정상 1
    [Test]
    public void 처음_출석하는_상태면_오늘_받을_수_있다()
    {
        // 준비: 0칸, 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 12/10에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(10));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    // 정상 2
    [Test]
    public void 처음_출석하는_상태면_오늘_받을_칸은_1이다()
    {
        // 준비: 0칸, 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay();

        // 확인: 1이어야 한다.
        Assert.That(todayDay, Is.EqualTo(1));
    }

    // 정상 3
    [Test]
    public void 처음_출석하는_상태면_1일차는_Ready이고_나머지는_Wait이다()
    {
        // 준비: 0칸, 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 12/10에 7칸의 상태를 읽는다.
        SlotState[] states = GetAllSlotStates(attendance, December(10));

        // 확인: 1일차는 Ready, 2~7일차는 Wait이어야 한다.
        Assert.That(states, Is.EqualTo(new[]
        {
            SlotState.Ready, SlotState.Wait, SlotState.Wait, SlotState.Wait,
            SlotState.Wait, SlotState.Wait, SlotState.Wait,
        }));
    }

    // 정상 4
    [Test]
    public void 세_칸을_받고_다음_날이면_받을_수_있다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 12/11에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(11));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    // 정상 5
    [Test]
    public void 세_칸을_받았으면_오늘_받을_칸은_4이다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay();

        // 확인: 4여야 한다.
        Assert.That(todayDay, Is.EqualTo(4));
    }

    // 정상 6
    [Test]
    public void 세_칸을_받고_다음_날이면_1부터_3일차는_Done_4일차는_Ready_나머지는_Wait이다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 12/11에 7칸의 상태를 읽는다.
        SlotState[] states = GetAllSlotStates(attendance, December(11));

        // 확인: 1~3일차는 Done, 4일차는 Ready, 5~7일차는 Wait이어야 한다.
        Assert.That(states, Is.EqualTo(new[]
        {
            SlotState.Done, SlotState.Done, SlotState.Done, SlotState.Ready,
            SlotState.Wait, SlotState.Wait, SlotState.Wait,
        }));
    }

    // 정상 7
    [Test]
    public void 칸_수_3과_날짜_12월_10일로_만들면_그대로_들고_있다()
    {
        // 준비와 실행: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 확인: 칸 수는 3, 마지막 수령 날짜는 12/10이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(10)));
    }

    // 경계 1
    [Test]
    public void 세_칸을_받고_같은_날이면_받을_수_없다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 같은 날 12/10에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(10));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    // 경계 2
    [Test]
    public void 세_칸을_받고_같은_날이면_1부터_3일차는_Done_나머지는_Wait이다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 같은 날 12/10에 7칸의 상태를 읽는다.
        SlotState[] states = GetAllSlotStates(attendance, December(10));

        // 확인: 1~3일차는 Done, 4~7일차는 Wait이어야 한다(Ready 칸 없음).
        Assert.That(states, Is.EqualTo(new[]
        {
            SlotState.Done, SlotState.Done, SlotState.Done, SlotState.Wait,
            SlotState.Wait, SlotState.Wait, SlotState.Wait,
        }));
    }

    // 경계 3
    [Test]
    public void 세_칸을_받고_며칠_지난_날이면_받을_수_있다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 며칠 지난 12/15에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(15));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    // 경계 4
    [Test]
    public void 세_칸을_받고_며칠_지난_날이면_1부터_3일차는_Done_4일차는_Ready이다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 며칠 지난 12/15에 7칸의 상태를 읽는다.
        SlotState[] states = GetAllSlotStates(attendance, December(15));

        // 확인: 1~3일차는 Done, 4일차는 Ready, 5~7일차는 Wait이어야 한다(1일차로 돌아가지 않는다).
        Assert.That(states, Is.EqualTo(new[]
        {
            SlotState.Done, SlotState.Done, SlotState.Done, SlotState.Ready,
            SlotState.Wait, SlotState.Wait, SlotState.Wait,
        }));
    }

    // 경계 5
    [Test]
    public void 일곱_칸을_받고_같은_날이면_받을_수_없다()
    {
        // 준비: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(7, December(10));

        // 실행: 같은 날 12/10에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(10));

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    // 경계 6
    [Test]
    public void 일곱_칸을_받고_같은_날이면_일곱_칸_모두_Done이다()
    {
        // 준비: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(7, December(10));

        // 실행: 같은 날 12/10에 7칸의 상태를 읽는다.
        SlotState[] states = GetAllSlotStates(attendance, December(10));

        // 확인: 일곱 칸 모두 Done이어야 한다.
        Assert.That(states, Is.All.EqualTo(SlotState.Done));
    }

    // 경계 7
    [Test]
    public void 일곱_칸을_받고_다음_날이면_받을_수_있다()
    {
        // 준비: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(7, December(10));

        // 실행: 다음 날 12/11에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(11));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    // 경계 8
    [Test]
    public void 일곱_칸을_받았으면_오늘_받을_칸은_1이다()
    {
        // 준비: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(7, December(10));

        // 실행: 오늘 받을 칸을 묻는다.
        int todayDay = attendance.GetTodayDay();

        // 확인: 1이어야 한다.
        Assert.That(todayDay, Is.EqualTo(1));
    }

    // 경계 9
    [Test]
    public void 일곱_칸을_받고_다음_날이면_1일차는_Ready이고_나머지는_Wait이다()
    {
        // 준비: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(7, December(10));

        // 실행: 다음 날 12/11에 7칸의 상태를 읽는다.
        SlotState[] states = GetAllSlotStates(attendance, December(11));

        // 확인: 1일차는 Ready, 2~7일차는 Wait이어야 한다.
        Assert.That(states, Is.EqualTo(new[]
        {
            SlotState.Ready, SlotState.Wait, SlotState.Wait, SlotState.Wait,
            SlotState.Wait, SlotState.Wait, SlotState.Wait,
        }));
    }

    // 경계 10
    [Test]
    public void 마지막_수령보다_앞선_날이면_받을_수_있다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 앞선 날 12/5에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(5));

        // 확인: 받을 수 있어야 한다(시계 조작은 막지 않는다).
        Assert.That(canClaim, Is.True);
    }

    // 경계 11
    [Test]
    public void 칸_수_7로_만들면_예외_없이_7을_들고_있다()
    {
        // 준비: 칸 수 7(끝)로 만들 준비를 한다.
        Attendance attendance = null;

        // 실행: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Assert.DoesNotThrow(() => attendance = new Attendance(7, December(10)));

        // 확인: 칸 수는 7이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    // 경계 12
    [Test]
    public void 시각이_있는_날짜로_만들면_마지막_수령_날짜는_날짜만_남는다()
    {
        // 준비와 실행: 마지막 수령 12/10 23:59인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10, 23, 59));

        // 확인: 마지막 수령 날짜는 12/10 00:00이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(10)));
    }

    // 경계 13
    [Test]
    public void 날짜_없이_만들면_마지막_수령_날짜는_null이다()
    {
        // 준비와 실행: 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 확인: 마지막 수령 날짜는 null이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    // 경계 14
    [Test]
    public void 같은_날의_다른_시각이면_받을_수_없다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 같은 날 12/10 23:59에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(December(10, 23, 59));

        // 확인: 날짜만 비교하므로 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    // 예외 1 · 2
    [TestCase(8)]
    [TestCase(-1)]
    public void 칸_수가_0부터_7_밖이면_받은_칸_수_범위를_알리는_예외가_난다(int claimedCount)
    {
        // 준비와 실행: 범위 밖 칸 수로 출석을 만든다.
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Attendance(claimedCount, December(10)));

        // 확인: 메시지에 「받은 칸 수는 0~7이어야 합니다」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain(ClaimedCountRangeMessage));
    }

    // 예외 3 · 4
    [TestCase(0)]
    [TestCase(8)]
    public void 일차가_1부터_7_밖이면_일차_범위를_알리는_예외가_난다(int day)
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 12/11에 범위 밖 일차의 상태를 묻는다.
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => attendance.GetSlotState(day, December(11)));

        // 확인: 메시지에 「일차는 1~7이어야 합니다」가 있어야 한다.
        Assert.That(exception.Message, Does.Contain(DayRangeMessage));
    }

    // 이슈 3 정상 1
    [Test]
    public void 처음_출석하는_상태에서_수령하면_성공하고_칸_수는_1_날짜는_그날이다()
    {
        // 준비: 0칸, 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 12/10에 수령한다.
        bool claimed = attendance.TryClaim(December(10));

        // 확인: 성공하고 칸 수 1, 마지막 수령 날짜 12/10이어야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(10)));
    }

    // 이슈 3 정상 2
    [Test]
    public void 세_칸을_받고_며칠_지난_날에_수령하면_칸_수는_4_날짜는_그날이다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 며칠 지난 12/15에 수령한다.
        bool claimed = attendance.TryClaim(December(15));

        // 확인: 성공하고 칸 수 4(1일차로 돌아가지 않음), 마지막 수령 날짜 12/15여야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(15)));
    }

    // 이슈 3 정상 3
    [Test]
    public void 여섯_칸을_받고_다음_날에_수령하면_칸_수는_7_날짜는_그날이다()
    {
        // 준비: 6칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(6, December(10));

        // 실행: 다음 날 12/11에 수령한다.
        bool claimed = attendance.TryClaim(December(11));

        // 확인: 성공하고 칸 수 7, 마지막 수령 날짜 12/11이어야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(11)));
    }

    // 이슈 3 경계 1
    [Test]
    public void 여섯_칸을_받고_다음_날에_수령하면_그날은_일곱_칸_모두_Done이다()
    {
        // 준비: 6칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(6, December(10));

        // 실행: 12/11에 수령한 뒤 12/11로 7칸의 상태를 읽는다.
        attendance.TryClaim(December(11));
        SlotState[] states = GetAllSlotStates(attendance, December(11));

        // 확인: 일곱 칸 모두 Done이어야 한다.
        Assert.That(states, Is.All.EqualTo(SlotState.Done));
    }

    // 이슈 3 경계 2
    [Test]
    public void 일곱_칸을_받고_다음_날에_수령하면_칸_수는_1이_된다()
    {
        // 준비: 7칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(7, December(10));

        // 실행: 다음 날 12/11에 수령한다.
        bool claimed = attendance.TryClaim(December(11));

        // 확인: 성공하고 칸 수 1(새 바퀴), 마지막 수령 날짜 12/11이어야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(11)));
    }

    // 이슈 3 경계 3
    [Test]
    public void 시각이_있는_날에_수령하면_마지막_수령_날짜는_날짜만_남는다()
    {
        // 준비: 0칸, 날짜 없는 출석을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 12/10 23:59에 수령한다.
        attendance.TryClaim(December(10, 23, 59));

        // 확인: 마지막 수령 날짜는 12/10 00:00이어야 한다.
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(10)));
    }

    // 이슈 3 경계 4
    [Test]
    public void 마지막_수령보다_앞선_날에_수령하면_성공하고_날짜는_그날이다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(3, December(10));

        // 실행: 앞선 날 12/5에 수령한다.
        bool claimed = attendance.TryClaim(December(5));

        // 확인: 성공하고 칸 수 4, 마지막 수령 날짜 12/5여야 한다(시계 조작은 막지 않는다).
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(4));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(5)));
    }

    // 이슈 3 예외 1
    [Test]
    public void 오늘_이미_받았으면_수령은_실패하고_칸_수와_날짜는_그대로다()
    {
        // 준비: 1칸, 마지막 수령 12/10인 출석을 만든다.
        Attendance attendance = new Attendance(1, December(10));

        // 실행: 같은 날 12/10에 다시 수령한다.
        bool claimed = attendance.TryClaim(December(10));

        // 확인: 실패하고 칸 수 1, 마지막 수령 날짜 12/10 그대로여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(December(10)));
    }

    // 이슈 3 예외 2
    [Test]
    public void 같은_날_두_번_수령하면_두_번째는_실패하고_칸_수는_1_그대로다()
    {
        // 준비: 0칸, 날짜 없는 출석을 12/10에 한 번 수령한다.
        Attendance attendance = new Attendance(0, null);
        attendance.TryClaim(December(10));

        // 실행: 같은 12/10에 한 번 더 수령한다.
        bool claimedAgain = attendance.TryClaim(December(10));

        // 확인: 두 번째는 실패하고 칸 수 1 그대로여야 한다.
        Assert.That(claimedAgain, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }
}
