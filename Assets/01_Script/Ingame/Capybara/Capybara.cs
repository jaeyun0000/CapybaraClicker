using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 피버 배율을 곱한 대미지만큼 골드를 올리고, 붙어 있는 연출을 모두 재생하며, 손 클릭이면 피버 게이지에 모은다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        // 같은 오브젝트의 연출 묶음을 찾아 둔다.
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 대미지가 0 이하면 아무것도 하지 않는다.
        if (clickInfo.Damage <= 0)
        {
            return;
        }

        // 손 클릭을 모으기 전에 지금 피버 배율을 읽어 둔다(피버를 시작한 클릭은 평소 대미지).
        double multiplier = FeverManager.Instance.DamageMultiplier;

        // 배율을 곱한 대미지로 새 클릭 정보를 만든다.
        ClickInfo multipliedInfo = new ClickInfo(clickInfo.Damage * multiplier, clickInfo.HitPosition, clickInfo.ClickType);

        // 곱한 대미지를 골드 재화로 만들어 더한다.
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, multipliedInfo.Damage));

        // 곱한 대미지로 연출을 모두 재생한다.
        _feedbackContainer.PlayAll(multipliedInfo);

        // 손 클릭이면 피버 게이지에 모은다.
        if (clickInfo.ClickType == ClickType.Manual)
        {
            FeverManager.Instance.AddClick();
        }
    }
}
