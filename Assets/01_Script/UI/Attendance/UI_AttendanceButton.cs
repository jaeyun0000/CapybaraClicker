using UnityEngine;
using UnityEngine.UI;

// HUD 출석 버튼을 누르면 출석 창을 열고, 받을 보상이 있으면 빨간 점을 켜며, 시작할 때 받을 수 있으면 출석 창을 한 번 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼을 누르면 출석 창을 연다.
        _button.onClick.AddListener(_popup.Open);

        // 출석 기록이 바뀌거나 다시 판정하라는 알림이 오면 빨간 점을 다시 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += HandleAttendanceChanged;

        // 오늘 받을 수 있는지로 빨간 점을 그린다.
        bool canClaim = AttendanceManager.Instance.CanClaim;
        _redDot.SetActive(canClaim);

        // 받을 수 있으면 출석 창을 한 번 연다.
        if (canClaim)
        {
            _popup.Open();
        }
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다.
        if (_button != null && _popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }

        // 출석 기록 이벤트 구독을 푼다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= HandleAttendanceChanged;
        }
    }

    private void HandleAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 오늘 받을 수 있는지로 빨간 점을 다시 그린다.
        _redDot.SetActive(AttendanceManager.Instance.CanClaim);
    }
}
