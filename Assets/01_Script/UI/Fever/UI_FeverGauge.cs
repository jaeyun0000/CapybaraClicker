using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 피버 상태가 바뀌면 게이지 채움, 그림, 글자, 배너를 다시 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;                  // Gauge > Fill
    [SerializeField] private TextMeshProUGUI _percentText; // Gauge > Percent
    [SerializeField] private GameObject _banner;           // Banner
    [SerializeField] private Sprite _normalFillSprite;     // Main_FeverGaugeFill
    [SerializeField] private Sprite _feverFillSprite;      // FeverGaugeFill_Fever

    private void Start()
    {
        // 피버 상태가 바뀌면 다시 그린다.
        FeverManager.Instance.OnFeverChanged += Draw;

        // 지금 피버 상태로 한 번 그린다.
        Draw(FeverManager.Instance.Get());
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 푼다.
        if (FeverManager.Instance != null)
        {
            FeverManager.Instance.OnFeverChanged -= Draw;
        }
    }

    private void Draw(IReadOnlyFever fever)
    {
        // 게이지를 모은 만큼 평소 그림으로 채운다.
        _fill.fillAmount = fever.GaugeRatio;
        _fill.sprite = _normalFillSprite;

        // 찬 정도를 버림한 퍼센트 글자로 적는다.
        _percentText.text = $"{Mathf.FloorToInt(fever.GaugeRatio * 100f)}%";

        // 피버가 아니므로 배너를 끈다.
        _banner.SetActive(false);
    }
}
