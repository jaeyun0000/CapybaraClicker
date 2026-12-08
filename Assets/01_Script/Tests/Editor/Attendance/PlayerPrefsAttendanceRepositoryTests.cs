using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// 출석 저장소 PlayerPrefsAttendanceRepository가 계정의 PlayerPrefs 키에서 출석 기록을 바르게 읽고, 깨진 값이면 경고 뒤 처음 상태를 돌려주는지 확인하는 테스트.
public class PlayerPrefsAttendanceRepositoryTests
{
    private const string TestEmail = "attendance-test@clicker.dev";
    private const string ClaimedCountKey = TestEmail + "_Attendance_ClaimedCount";
    private const string LastClaimDateKey = TestEmail + "_Attendance_LastClaimDate";
    private const string SavedDate = "2026-12-10";
    private const string BrokenValue = "abc";
    private const string SlashDate = "2026/12/10";
    private const string BrokenWarning = "출석 기록을 읽을 수 없어 처음 상태로 시작합니다";

    private static readonly DateTime SavedDateValue = new DateTime(2026, 12, 10);

    [SetUp]
    public void SetUp()
    {
        // 테스트 계정의 두 키를 지우고 시작한다.
        PlayerPrefs.DeleteKey(ClaimedCountKey);
        PlayerPrefs.DeleteKey(LastClaimDateKey);
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트 계정의 두 키를 지운다.
        PlayerPrefs.DeleteKey(ClaimedCountKey);
        PlayerPrefs.DeleteKey(LastClaimDateKey);
    }

    // 정상 8
    [Test]
    public void 칸_수_3과_날짜가_있으면_그_기록을_돌려주고_경고가_없다()
    {
        // 준비: 칸 수 3, 날짜 2026-12-10을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKey, 3);
        PlayerPrefs.SetString(LastClaimDateKey, SavedDate);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 칸 수 3, 날짜 12/10이고 경고가 없어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(SavedDateValue));
        LogAssert.NoUnexpectedReceived();
    }

    // 경계 15
    [Test]
    public void 두_키가_모두_없으면_처음_상태를_돌려주고_경고가_없다()
    {
        // 준비: 키를 넣지 않은 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 칸 수 0, 날짜 null이고 경고가 없어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }

    // 경계 16
    [Test]
    public void 칸_수_7과_날짜가_있으면_칸_수_7인_기록을_돌려주고_경고가_없다()
    {
        // 준비: 칸 수 7(끝), 날짜 2026-12-10을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKey, 7);
        PlayerPrefs.SetString(LastClaimDateKey, SavedDate);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 칸 수 7이고 경고가 없어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        LogAssert.NoUnexpectedReceived();
    }

    // 예외 5
    [TestCase(null)]
    [TestCase("")]
    public void 이메일이_비어_있으면_예외가_난다(string email)
    {
        // 준비와 실행과 확인: 빈 이메일로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new PlayerPrefsAttendanceRepository(email));
    }

    // 예외 6
    [Test]
    public void 칸_수_키에_글자가_들어_있으면_경고_뒤_처음_상태를_돌려준다()
    {
        // 준비: 칸 수 키에 글자 abc를 넣는다.
        PlayerPrefs.SetString(ClaimedCountKey, BrokenValue);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);
        LogAssert.Expect(LogType.Warning, new Regex(BrokenWarning));

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 경고 한 줄 뒤 칸 수 0, 날짜 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }

    // 예외 7 · 8
    [TestCase(8)]
    [TestCase(-1)]
    public void 칸_수_키가_범위_밖이면_경고_뒤_처음_상태를_돌려준다(int claimedCount)
    {
        // 준비: 칸 수 키에 범위 밖 값을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKey, claimedCount);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);
        LogAssert.Expect(LogType.Warning, new Regex(BrokenWarning));

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 경고 한 줄 뒤 칸 수 0, 날짜 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }

    // 예외 9
    [Test]
    public void 날짜_키가_날짜로_읽히지_않으면_경고_뒤_처음_상태를_돌려준다()
    {
        // 준비: 칸 수 3, 날짜 키에 글자 abc를 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKey, 3);
        PlayerPrefs.SetString(LastClaimDateKey, BrokenValue);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);
        LogAssert.Expect(LogType.Warning, new Regex(BrokenWarning));

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 경고 한 줄 뒤 칸 수 0, 날짜 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }

    // 경계 19
    [Test]
    public void 칸_수_키만_3이고_날짜_키가_없으면_칸_수_3_날짜_null인_기록을_돌려주고_경고가_없다()
    {
        // 준비: 칸 수 3만 넣고 날짜 키는 넣지 않는다.
        PlayerPrefs.SetInt(ClaimedCountKey, 3);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 칸 수 3, 날짜 null이고 경고가 없어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }

    // 경계 20
    [Test]
    public void 날짜_키만_있고_칸_수_키가_없으면_칸_수_0_그_날짜인_기록을_돌려주고_경고가_없다()
    {
        // 준비: 날짜 2026-12-10만 넣고 칸 수 키는 넣지 않는다.
        PlayerPrefs.SetString(LastClaimDateKey, SavedDate);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 칸 수 0, 날짜 12/10이고 경고가 없어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(SavedDateValue));
        LogAssert.NoUnexpectedReceived();
    }

    // 예외 10
    [Test]
    public void 날짜_키의_형식이_다르면_경고_뒤_처음_상태를_돌려준다()
    {
        // 준비: 칸 수 3, 날짜 키에 2026/12/10(형식이 다름)을 넣는다.
        PlayerPrefs.SetInt(ClaimedCountKey, 3);
        PlayerPrefs.SetString(LastClaimDateKey, SlashDate);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);
        LogAssert.Expect(LogType.Warning, new Regex(BrokenWarning));

        // 실행: 기록을 읽는다.
        Attendance attendance = repository.Load();

        // 확인: 경고 한 줄 뒤 칸 수 0, 날짜 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
        LogAssert.NoUnexpectedReceived();
    }
}
