using System;
using System.Globalization;
using UnityEngine;

// 출석 기록을 계정(이메일)마다 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKey = "Attendance_ClaimedCount";
    private const string LastClaimDateKey = "Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";
    private const string BrokenRecordWarning = "출석 기록을 읽을 수 없어 처음 상태로 시작합니다.";

    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 칸인지 정할 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public Attendance Load()
    {
        // 계정의 두 키를 만든다.
        string countKey = GetKey(ClaimedCountKey);
        string dateKey = GetKey(LastClaimDateKey);

        // 칸 수 키가 있으면 정수로 읽는다. 정수가 아니면 int.MinValue가 나와 범위 검사에서 걸린다.
        int claimedCount = 0;
        if (PlayerPrefs.HasKey(countKey))
        {
            claimedCount = PlayerPrefs.GetInt(countKey, int.MinValue);
            if (claimedCount < 0 || claimedCount > AttendanceRewardTableSO.DayCount)
            {
                Debug.LogWarning($"{BrokenRecordWarning} 키: {countKey}, 값: {PlayerPrefs.GetString(countKey, claimedCount.ToString(CultureInfo.InvariantCulture))}");
                return new Attendance(0, null);
            }
        }

        // 날짜 키가 있으면 yyyy-MM-dd로 읽는다. 읽히지 않으면 경고 뒤 처음 상태다.
        DateTime? lastClaimDate = null;
        if (PlayerPrefs.HasKey(dateKey))
        {
            string dateText = PlayerPrefs.GetString(dateKey, string.Empty);
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                Debug.LogWarning($"{BrokenRecordWarning} 키: {dateKey}, 값: {dateText}");
                return new Attendance(0, null);
            }

            lastClaimDate = date;
        }

        // 읽은 값으로 출석 기록을 만든다.
        return new Attendance(claimedCount, lastClaimDate);
    }

    public void Save(IReadOnlyAttendance attendance)
    {
        // 저장할 기록이 없으면 예외를 던진다.
        if (attendance == null)
        {
            throw new ArgumentNullException(nameof(attendance), "저장할 출석 기록이 없습니다.");
        }

        // 칸 수를 저장한다.
        PlayerPrefs.SetInt(GetKey(ClaimedCountKey), attendance.ClaimedCount);

        // 날짜가 있으면 yyyy-MM-dd로 저장하고, 없으면 날짜 키를 지운다.
        string dateKey = GetKey(LastClaimDateKey);
        if (attendance.LastClaimDate.HasValue)
        {
            PlayerPrefs.SetString(dateKey, attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }
        else
        {
            PlayerPrefs.DeleteKey(dateKey);
        }

        // 디스크에 한 번 쓴다.
        PlayerPrefs.Save();
    }

    // 키를 만드는 유일한 곳. 예: capy@clicker.dev_Attendance_ClaimedCount
    private string GetKey(string name)
    {
        return $"{_email}_{name}";
    }
}
