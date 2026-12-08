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

    private const string OtherEmail = "attendance-test-b@clicker.dev";
    private const string OtherClaimedCountKey = OtherEmail + "_Attendance_ClaimedCount";
    private const string OtherLastClaimDateKey = OtherEmail + "_Attendance_LastClaimDate";
    private const string PreviousDate = "2026-12-09";

    private static readonly DateTime SavedDateValue = new DateTime(2026, 12, 10);

    [SetUp]
    public void SetUp()
    {
        // 테스트 계정 두 개의 키를 모두 지우고 시작한다.
        PlayerPrefs.DeleteKey(ClaimedCountKey);
        PlayerPrefs.DeleteKey(LastClaimDateKey);
        PlayerPrefs.DeleteKey(OtherClaimedCountKey);
        PlayerPrefs.DeleteKey(OtherLastClaimDateKey);
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트 계정 두 개의 키를 모두 지운다.
        PlayerPrefs.DeleteKey(ClaimedCountKey);
        PlayerPrefs.DeleteKey(LastClaimDateKey);
        PlayerPrefs.DeleteKey(OtherClaimedCountKey);
        PlayerPrefs.DeleteKey(OtherLastClaimDateKey);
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

    // 이슈 3 정상 4
    [Test]
    public void 칸_수_3과_날짜를_저장하면_칸_수_키는_3_날짜_키는_yyyy_MM_dd다()
    {
        // 준비: 저장소와 3칸, 마지막 수령 12/10인 출석을 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);
        Attendance attendance = new Attendance(3, SavedDateValue);

        // 실행: 저장한다.
        repository.Save(attendance);

        // 확인: 칸 수 키는 3, 날짜 키는 2026-12-10이어야 한다.
        Assert.That(PlayerPrefs.GetInt(ClaimedCountKey, -1), Is.EqualTo(3));
        Assert.That(PlayerPrefs.GetString(LastClaimDateKey, string.Empty), Is.EqualTo(SavedDate));
    }

    // 이슈 3 정상 5
    [Test]
    public void 칸_수_3과_날짜를_저장한_뒤_새_저장소로_읽으면_그_기록이고_경고가_없다()
    {
        // 준비: 3칸, 마지막 수령 12/10인 출석을 저장한다.
        new PlayerPrefsAttendanceRepository(TestEmail).Save(new Attendance(3, SavedDateValue));

        // 실행: 같은 이메일의 새 저장소로 읽는다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(TestEmail).Load();

        // 확인: 칸 수 3, 날짜 12/10이고 경고가 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(3));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(SavedDateValue));
        LogAssert.NoUnexpectedReceived();
    }

    // 이슈 3 경계 5
    [Test]
    public void 칸_수_7과_날짜를_저장한_뒤_새_저장소로_읽으면_칸_수_7이고_경고가_없다()
    {
        // 준비: 7칸(끝), 마지막 수령 12/10인 출석을 저장한다.
        new PlayerPrefsAttendanceRepository(TestEmail).Save(new Attendance(7, SavedDateValue));

        // 실행: 같은 이메일의 새 저장소로 읽는다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(TestEmail).Load();

        // 확인: 칸 수 7, 날짜 12/10이고 경고가 없어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(7));
        Assert.That(loaded.LastClaimDate, Is.EqualTo(SavedDateValue));
        LogAssert.NoUnexpectedReceived();
    }

    // 이슈 3 경계 6
    [Test]
    public void 날짜_없는_기록을_저장하면_칸_수_키는_0이고_날짜_키는_없다()
    {
        // 준비: 날짜 키에 2026-12-09를 넣고, 0칸, 날짜 없는 출석을 만든다.
        PlayerPrefs.SetString(LastClaimDateKey, PreviousDate);
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);
        Attendance attendance = new Attendance(0, null);

        // 실행: 저장한다.
        repository.Save(attendance);

        // 확인: 칸 수 키는 0이고 날짜 키는 없어야 한다.
        Assert.That(PlayerPrefs.GetInt(ClaimedCountKey, -1), Is.EqualTo(0));
        Assert.That(PlayerPrefs.HasKey(LastClaimDateKey), Is.False);
    }

    // 이슈 3 경계 7
    [Test]
    public void A_계정에_저장해도_기록이_없는_B_계정은_처음_상태다()
    {
        // 준비: A 이메일 저장소에 3칸, 12/10을 저장한다.
        new PlayerPrefsAttendanceRepository(TestEmail).Save(new Attendance(3, SavedDateValue));

        // 실행: 기록이 없는 B 이메일 저장소로 읽는다.
        Attendance loaded = new PlayerPrefsAttendanceRepository(OtherEmail).Load();

        // 확인: 칸 수 0, 날짜 null이어야 한다.
        Assert.That(loaded.ClaimedCount, Is.EqualTo(0));
        Assert.That(loaded.LastClaimDate, Is.Null);
    }

    // 이슈 3 예외 3
    [Test]
    public void null을_저장하면_ArgumentNullException이_난다()
    {
        // 준비: 저장소를 만든다.
        PlayerPrefsAttendanceRepository repository = new PlayerPrefsAttendanceRepository(TestEmail);

        // 실행과 확인: null을 저장하면 ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(() => repository.Save(null));
    }
}
