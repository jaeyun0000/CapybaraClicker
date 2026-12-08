using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나에 일차, 보상 글, 재화 아이콘과 칸 상태(체크, 강조)를 그리고, 받은 칸의 체크를 튀어나오게 하는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    private const string GoldName = "골드";
    private const string GemName = "젬";

    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _highlight;

    [Header("체크 튀어나옴 (DOPunchScale)")]
    [SerializeField] private float _checkPunchScale = 0.2f;
    [SerializeField] private float _checkPunchDuration = 0.15f;
    [SerializeField] private int _checkPunchVibrato = 5;
    [SerializeField] private float _checkPunchElasticity = 0.5f;

    private Vector3 _checkOriginalScale;

    private void Awake()
    {
        // 체크의 원래 크기를 기억해 둔다.
        _checkOriginalScale = _check.transform.localScale;
    }

    private void OnDisable()
    {
        // 체크의 트윈을 끊는다.
        _check.transform.DOKill();

        // 체크를 원래 크기로 되돌린다.
        _check.transform.localScale = _checkOriginalScale;
    }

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

    public void PlayCheckPunch()
    {
        // 체크의 이전 트윈을 끊는다.
        _check.transform.DOKill();

        // 원래 크기로 되돌린 뒤 펀치 스케일로 튀어나오게 한다.
        _check.transform.localScale = _checkOriginalScale;
        _check.transform.DOPunchScale(Vector3.one * _checkPunchScale, _checkPunchDuration, _checkPunchVibrato, _checkPunchElasticity);
    }
}
