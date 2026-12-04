using DG.Tweening;
using UnityEngine;

// 자기 Transform을 움찔하게 튕기는 연출 컴포넌트.
public class ScaleFeedback : MonoBehaviour, IFeedback
{
    [Header("움찔 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    private Vector3 _originalScale;

    private void Awake()
    {
        // 원래 크기를 기억해 둔다.
        _originalScale = transform.localScale;
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 이전 크기 Tween을 끊는다.
        transform.DOKill();

        // 원래 크기로 되돌린 뒤 다시 튕긴다.
        transform.localScale = _originalScale;
        transform.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}
