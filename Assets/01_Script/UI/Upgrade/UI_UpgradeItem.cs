using Gpm.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 목록의 한 칸에 레벨·이름·설명·비용을 그리고, 구매 버튼을 유스케이스와 잇는 UI 클래스.
// InfiniteScroll이 칸을 재활용하므로, 어떤 업그레이드를 그릴지는 UpdateData로 받는다.
public class UI_UpgradeItem : InfiniteScrollItem
{
    private const string MaxCostText = "MAX";

    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private readonly PurchaseUpgradeUseCase _purchaseUseCase = new PurchaseUpgradeUseCase();

    // 지금 이 칸이 그리는 업그레이드. 데이터를 받기 전에는 없다.
    private UpgradeType? _type;

    private void Start()
    {
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;

        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 이미 데이터를 받았으면 지금 값으로 그린다.
        RefreshCurrent();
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

    public override void UpdateData(InfiniteScrollData scrollData)
    {
        base.UpdateData(scrollData);

        // 재활용된 칸이 이번에 그릴 업그레이드 종류를 받는다.
        _type = ((UpgradeItemData)scrollData).Type;

        // 받은 종류의 지금 값으로 다시 그린다.
        RefreshCurrent();
    }

    private void OnCurrencyChanged(Currency currency)
    {
        // 재화가 바뀌면 살 수 있는지가 바뀌므로 다시 그린다.
        RefreshCurrent();
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 칸이 그리는 업그레이드가 아니면 무시한다.
        if (upgrade.Type != _type)
        {
            return;
        }

        Refresh(upgrade);
    }

    private void RefreshCurrent()
    {
        // 아직 데이터를 받지 못했으면 그릴 것이 없다.
        if (!_type.HasValue)
        {
            return;
        }

        Refresh(UpgradeManager.Instance.Get(_type.Value));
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

        // 살 수 있을 때만 구매 버튼을 켠다.
        _buyButton.interactable = _purchaseUseCase.CanExecute(upgrade.Type);
    }

    private void OnBuyButtonClicked()
    {
        // 데이터를 받기 전이면 살 것이 없다.
        if (!_type.HasValue)
        {
            return;
        }

        _purchaseUseCase.Execute(_type.Value);
    }
}
