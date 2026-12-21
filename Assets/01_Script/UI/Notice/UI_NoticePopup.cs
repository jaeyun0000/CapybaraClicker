using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 공지 창을 열고 닫으며, 공지를 한 줄씩 그리고, 불러오지 못하면 안내 문구를 보이며, 한 줄을 누르면 공지 내용 창을 여는 UI 클래스.
public class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private Transform _content;
    [SerializeField] private GameObject _noticeList;
    [SerializeField] private GameObject _errorText;
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    private readonly List<UI_NoticeItem> _items = new List<UI_NoticeItem>();

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫는다.
        _closeButton.onClick.AddListener(Close);
    }

    private void Start()
    {
        // 공지를 다시 불러오면 다시 그린다.
        NoticeManager.Instance.OnNoticesChanged += Refresh;
    }

    private void OnDestroy()
    {
        // 닫기 버튼 연결을 푼다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 줄마다 누름 알림 구독을 푼다.
        foreach (UI_NoticeItem item in _items)
        {
            if (item != null)
            {
                item.OnClicked -= HandleItemClicked;
            }
        }

        // 공지 이벤트 구독을 푼다.
        if (NoticeManager.Instance != null)
        {
            NoticeManager.Instance.OnNoticesChanged -= Refresh;
        }
    }

    private void OnEnable()
    {
        // 켜질 때마다 지금 공지로 그린다.
        Refresh();
    }

    public void Open()
    {
        // 창을 켠다. 켜지면 OnEnable이 공지를 그린다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void Refresh()
    {
        // 불러오지 못했으면 목록 대신 안내 문구를 보인다.
        bool isFailed = NoticeManager.Instance.IsLoadFailed;
        _noticeList.SetActive(!isFailed);
        _errorText.SetActive(isFailed);
        if (isFailed)
        {
            return;
        }

        // 줄이 모자라면 프리팹으로 더 만들고, 누르면 알리도록 연결한다.
        IReadOnlyList<Notice> notices = NoticeManager.Instance.Notices;
        while (_items.Count < notices.Count)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.OnClicked += HandleItemClicked;
            _items.Add(item);
        }

        // 공지 수만큼 줄을 켜서 그리고, 남는 줄은 끈다.
        for (int i = 0; i < _items.Count; i++)
        {
            bool hasNotice = i < notices.Count;
            _items[i].gameObject.SetActive(hasNotice);
            if (hasNotice)
            {
                _items[i].Set(notices[i]);
            }
        }
    }

    private void HandleItemClicked(Notice notice)
    {
        // 누른 공지의 내용 창을 열고 목록 창은 닫는다.
        _detailPopup.Open(notice);
        Close();
    }
}