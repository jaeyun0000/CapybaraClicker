using UnityEngine;
using UnityEngine.UI;

// HUD 공지 버튼을 누르면 공지 창을 여는 UI 클래스.
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 공지 창을 연다.
        _button.onClick.AddListener(_popup.Open);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다.
        if (_button != null && _popup != null)
        {
            _button.onClick.RemoveListener(_popup.Open);
        }
    }
}