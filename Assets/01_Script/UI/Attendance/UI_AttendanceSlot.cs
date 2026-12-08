using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나에 일차, 보상 글, 재화 아이콘과 칸 상태(체크, 강조)를 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    private const string GoldName = "골드";
    private const string GemName = "젬";

    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _highlight;

    public void SetReward(int day, Currency reward, Sprite icon)
    {
        // 재화 종류를 화면에 적을 이름으로 바꾼다.
        string currencyName = reward.Type == CurrencyType.Gold ? GoldName : GemName;

        // 일차와 보상을 Day 한 칸에 두 줄로 적는다. 둘째 줄은 Linked로 Amount 자리에 그려진다.
        _dayText.text = $"{day}일차\n+{reward.ToFormattedString()} {currencyName}";

        // 재화 아이콘을 바꾼다.
        _coinImage.sprite = icon;
    }

    public void SetState(SlotState state)
    {
        // 받은 칸이면 체크를 켜고, 아니면 끈다.
        _check.SetActive(state == SlotState.Done);

        // 오늘 받을 칸이면 강조를 켜고, 아니면 끈다.
        _highlight.SetActive(state == SlotState.Ready);
    }
}
