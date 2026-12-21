using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 하나의 종류, 제목, 내용을 그리고, 「목록으로」를 누르면 공지 목록으로 돌아가는 UI 클래스.
public class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _subjectText;
    [SerializeField] private TextMeshProUGUI _bodyText;
    [SerializeField] private ScrollRect _bodyScroll;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticePopup _listPopup;

    private void Awake()
    {
        // 「목록으로」를 누르면 목록으로 돌아가고, 닫기를 누르면 창을 닫는다.
        _listButton.onClick.AddListener(HandleListButtonClicked);
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다.
        if (_listButton != null)
        {
            _listButton.onClick.RemoveListener(HandleListButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    public void Open(Notice notice)
    {
        // 태그, 제목, 내용을 그리고 창을 켠다.
        _tag.Set(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;
        gameObject.SetActive(true);

        // 내용을 맨 위부터 보이게 한다.
        _bodyScroll.verticalNormalizedPosition = 1f;
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void HandleListButtonClicked()
    {
        // 이 창을 닫고 목록 창을 연다.
        Close();
        _listPopup.Open();
    }
}