using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄에 레벨·이름·설명·비용을 그리고, 구매 버튼을 유스케이스와 잇는 UI 클래스.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUseCase;

    private void Start()
    {
        _purchaseUseCase = new PurchaseUpgradeUseCase();

        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;

        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnDestroy()
    {
        if (_buyButton != null)
        {
            _buyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }
    }

    private void OnCurrencyChanged(Currency currency)
    {
        Refresh(UpgradeManager.Instance.Get(_type));
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        if (upgrade.Type != _type)
        {
            return;
        }

        Refresh(upgrade);
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        // 레벨을 "Lv.3" 형식으로 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";

        // 이름은 기획 값의 이름을 적는다.
        _nameText.text = upgrade.Spec.Name;

        // 설명 형식의 {0}에 지금 효과를 넣어 적는다.
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적는다.
        _costText.text = upgrade.IsMaxLevel ? MaxCostText : upgrade.Cost.ToFormattedString();

        _buyButton.interactable = _purchaseUseCase.CanExecute(_type);
    }

    private void OnBuyButtonClicked()
    {
        _purchaseUseCase.Execute(_type);
    }
}
