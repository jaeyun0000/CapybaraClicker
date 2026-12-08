using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상과 칸 상태, 안내 문구를 그리고, 「보상 수령」 버튼으로 오늘 보상을 받은 뒤 수령 연출을 재생하는 UI 클래스.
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
    [SerializeField] private Button _claimButton;

    [Header("수령 연출")]
    [SerializeField] private RectTransform _raysTransform;
    [SerializeField] private Image[] _fadeImages;
    [SerializeField] private float _effectDuration = 0.8f;
    [SerializeField] private float _effectFadeInDuration = 0.2f;
    [SerializeField] private float _effectFadeOutDelay = 0.4f;
    [SerializeField] private float _raysRotation = 360f;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private Sequence _effectSequence;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫는다.
        _closeButton.onClick.AddListener(Close);

        // 「보상 수령」 버튼을 누르면 유스케이스로 처리한다.
        _claimButton.onClick.AddListener(HandleClaimButtonClicked);
    }

    private void Start()
    {
        // 출석 기록이 바뀌면 다시 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += HandleAttendanceChanged;
    }

    private void OnDestroy()
    {
        // 닫기 버튼 연결을 푼다.
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
        }

        // 「보상 수령」 버튼 연결을 푼다.
        if (_claimButton != null)
        {
            _claimButton.onClick.RemoveListener(HandleClaimButtonClicked);
        }

        // 출석 기록 이벤트 구독을 푼다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= HandleAttendanceChanged;
        }
    }

    private void OnEnable()
    {
        // 프리팹에 켜진 채 저장된 수령 연출을 끈다.
        StopEffects();

        // 칸과 문구, 버튼을 그린다.
        Refresh();
    }

    private void OnDisable()
    {
        // 진행 중인 연출 트윈을 끊고 연출을 끈다.
        StopEffects();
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

    private void Refresh()
    {
        // 7칸에 일차별 보상과 재화 아이콘, 칸 상태를 그린다.
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = AttendanceManager.Instance.GetReward(day);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].SetReward(day, reward, icon);
            _slots[i].SetState(AttendanceManager.Instance.GetSlotState(day));
        }

        // 오늘 받을 수 있는지를 한 번만 묻는다.
        bool canClaim = _claimUseCase.CanExecute();

        // 받을 수 있는지에 따라 안내 문구를 고른다.
        _messageText.text = canClaim ? CanClaimMessage : ClaimedMessage;

        // 받을 수 있을 때만 「보상 수령」 버튼을 켠다.
        _claimButton.interactable = canClaim;
    }

    private void HandleAttendanceChanged(IReadOnlyAttendance attendance)
    {
        // 바뀐 기록으로 칸과 문구, 버튼을 다시 그린다.
        Refresh();
    }

    private void HandleClaimButtonClicked()
    {
        // 유스케이스로 수령한다. 받을 수 없으면 연출 없이 끝낸다.
        if (!_claimUseCase.Execute())
        {
            return;
        }

        // 방금 받은 칸의 체크를 튀어나오게 한다.
        int day = AttendanceManager.Instance.Get().ClaimedCount;
        _slots[day - 1].PlayCheckPunch();

        // 이전 연출을 끊는다.
        StopEffects();

        // 연출을 모두 켜고 광선 각도와 이미지 알파를 처음으로 맞춘다.
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(true);
        }

        _raysTransform.localRotation = Quaternion.identity;

        // 받은 칸의 중심(월드 좌표)으로 칸 연출 세 개를 옮긴다. 팝업 바로 아래에 있는 화면 전체 연출(Confetti)은 그대로 둔다.
        RectTransform slotRect = (RectTransform)_slots[day - 1].transform;
        Vector3 slotCenter = slotRect.TransformPoint(slotRect.rect.center);
        foreach (GameObject effect in _effects)
        {
            if (effect.transform.parent != transform)
            {
                effect.transform.position = slotCenter;
            }
        }

        foreach (Image image in _fadeImages)
        {
            Color color = image.color;
            color.a = 0f;
            image.color = color;
        }

        // 광선 회전과 이미지 페이드를 같은 시작 시각 기준으로 Sequence에 넣는다.
        _effectSequence = DOTween.Sequence();
        _effectSequence.Insert(0f, _raysTransform.DOLocalRotate(new Vector3(0f, 0f, -_raysRotation), _effectDuration, RotateMode.FastBeyond360).SetEase(Ease.Linear));
        foreach (Image image in _fadeImages)
        {
            _effectSequence.Insert(0f, image.DOFade(1f, _effectFadeInDuration));
            _effectSequence.Insert(_effectFadeOutDelay, image.DOFade(0f, _effectDuration - _effectFadeOutDelay));
        }

        // 연출이 끝나면 연출을 모두 끈다.
        _effectSequence.OnComplete(StopEffects);
    }

    private void StopEffects()
    {
        // 진행 중인 연출 Sequence를 끊고 비운다.
        if (_effectSequence != null && _effectSequence.IsActive())
        {
            _effectSequence.Kill();
        }

        _effectSequence = null;

        // 연출을 모두 끈다.
        foreach (GameObject effect in _effects)
        {
            effect.SetActive(false);
        }
    }
}
