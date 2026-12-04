using UnityEngine;

// 자기와 자식에 붙은 IFeedback 연출을 모아 두었다가 한꺼번에 재생하는 컴포넌트.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자기와 자식에 붙은 연출을 모두 모아 둔다.
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 모아 둔 연출을 차례로 재생한다.
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.PlayFeedback(clickInfo);
        }
    }
}
