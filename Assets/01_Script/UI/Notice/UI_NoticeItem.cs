using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄에 태그, 제목, 내용을 그리고, 누르면 그 공지를 알리는 UI 클래스.
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    private Notice _notice;

    // 이 줄을 누르면 그린 공지를 담아 낸다.
    public event Action<Notice> OnClicked;

    private void Awake()
    {
        // 줄을 누르면 알린다.
        _button.onClick.AddListener(HandleButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다.
        if (_button != null)
        {
            _button.onClick.RemoveListener(HandleButtonClicked);
        }
    }

    public void Set(Notice notice)
    {
        // 공지를 기억하고 태그, 제목, 내용을 그린다.
        _notice = notice;
        _tag.Set(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;
    }

    private void HandleButtonClicked()
    {
        // 그린 공지를 담아 알린다.
        OnClicked?.Invoke(_notice);
    }
}