using TMPro;
using UnityEngine;

// 골드와 젬을 화면에 보여주고, 재화가 바뀔 때만 갱신한다.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화 변경 이벤트를 구독한다.
        GameManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 보여준다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    public void Refresh()
    {
        // 골드와 젬을 텍스트에 넣는다.
        _goldText.text = GameManager.Instance.Gold.ToString("N0");
        _gemText.text = GameManager.Instance.Gem.ToString("N0");
    }
}
