using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상과 칸 상태, 안내 문구를 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string CanClaimMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "오늘 보상을 받았어요. 내일 또 오세요!";

    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject[] _effects;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private TextMeshProUGUI _messageText;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫는다.
        _closeButton.onClick.AddListener(Close);
    }

    private void OnDestroy()
    {
        // 닫기 버튼 연결을 푼다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }
    }

    private void OnEnable()
    {
        // 프리팹에 켜진 채 저장된 수령 연출을 끈다.
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(false);
        }

        // 7칸에 일차별 보상과 재화 아이콘, 칸 상태를 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = AttendanceManager.Instance.GetReward(day);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].SetReward(day, reward, icon);
            _slots[i].SetState(AttendanceManager.Instance.GetSlotState(day));
        }

        // 오늘 받을 수 있는지에 따라 안내 문구를 고른다.
        _messageText.text = AttendanceManager.Instance.CanClaim ? CanClaimMessage : ClaimedMessage;
    }

    public void Open()
    {
        // 창을 켠다. 켜지면 OnEnable이 칸을 그린다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }
}
