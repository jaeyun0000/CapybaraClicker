using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류에 맞게 태그의 그림과 글자(공지·이벤트·업데이트)를 바꾸는 UI 클래스.
public class UI_NoticeTag : MonoBehaviour
{
    private const string NoticeLabel = "공지";
    private const string EventLabel = "이벤트";
    private const string UpdateLabel = "업데이트";

    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _label;
    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public void Set(NoticeType type)
    {
        // 종류에 맞는 그림과 글자를 고른다.
        switch (type)
        {
            case NoticeType.Event:
                _image.sprite = _eventSprite;
                _label.text = EventLabel;
                break;
            case NoticeType.Update:
                _image.sprite = _updateSprite;
                _label.text = UpdateLabel;
                break;
            default:
                _image.sprite = _noticeSprite;
                _label.text = NoticeLabel;
                break;
        }
    }
}