using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 표를 검사해 들고, 로그인한 계정의 출석 기록을 불러와 오늘 날짜로 판단하고, 수령을 기록·저장한 뒤 알리며, 앱이 돌아오면 다시 판정하라고 알리는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private IAttendanceRepository _repository;
    private IDateProvider _dateProvider;
    private Attendance _attendance;

    // 수령에 성공해 저장한 뒤, 그리고 앱이 포커스를 되찾을 때 한 번 낸다.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 받을 수 있는지. 오늘 날짜는 _dateProvider로 채운다.
    public bool CanClaim => _attendance.CanClaim(_dateProvider.Today);

    protected override void OnAwake()
    {
        // 보상 표가 연결되지 않았으면 출석을 시작할 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("출석 보상 표가 연결되지 않았습니다.");
        }

        // 보상 표가 규칙에 맞는지 검사한다. 틀리면 예외가 그대로 올라간다.
        _rewardTable.Validate();

        // 오늘 날짜는 기기 시계로 읽는다.
        _dateProvider = new DeviceDateProvider();

        // 로그인한 계정의 이메일을 읽는다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        // 로그인했으면 그 계정의 출석 기록을 불러온다.
        if (email != null)
        {
            _repository = new PlayerPrefsAttendanceRepository(email);
            _attendance = _repository.Load();
            return;
        }

        // 로그인하지 않았으면 처음 상태로 두고 경고를 남긴 뒤 LoginScene을 연다.
        _attendance = new Attendance(0, null);
        Debug.LogWarning($"{name}: 로그인한 계정이 없어 LoginScene을 엽니다.");
        SceneManager.LoadScene(LoginSceneName);
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 포커스를 잃을 때는 아무것도 하지 않는다.
        if (!hasFocus)
        {
            return;
        }

        // 날짜가 바뀌었을 수 있으니 다시 판정하라고 알린다. 기록은 바뀌지 않았으므로 저장하지 않는다.
        OnAttendanceChanged?.Invoke(_attendance);
    }

    public IReadOnlyAttendance Get()
    {
        // 출석 기록을 읽기 전용으로 돌려준다.
        return _attendance;
    }

    public SlotState GetSlotState(int day)
    {
        // 오늘 날짜를 채워 그 일차 칸의 상태를 묻는다.
        return _attendance.GetSlotState(day, _dateProvider.Today);
    }

    public Currency GetReward(int day)
    {
        // 그 일차의 보상을 표에서 읽어 돌려준다.
        return _rewardTable.GetReward(day);
    }

    public Currency GetTodayReward()
    {
        // 오늘 받을 칸의 보상을 표에서 읽어 돌려준다.
        return _rewardTable.GetReward(_attendance.GetTodayDay());
    }

    public bool TryClaim()
    {
        // 오늘 날짜로 수령을 기록한다. 이미 받았으면 저장도 알림도 없다.
        if (!_attendance.TryClaim(_dateProvider.Today))
        {
            return false;
        }

        // 바뀐 기록을 저장한다(로그인 전이라 저장소가 없으면 저장하지 않는다).
        _repository?.Save(_attendance);

        // 출석 기록이 바뀌었음을 알린다.
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }
}
