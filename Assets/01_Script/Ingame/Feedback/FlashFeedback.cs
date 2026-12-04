using DG.Tweening;
using UnityEngine;

// 자기 SpriteRenderer의 색을 번쩍였다가 원래 색으로 되돌리는 연출 컴포넌트.
[RequireComponent(typeof(SpriteRenderer))]
public class FlashFeedback : MonoBehaviour, IFeedback
{
    [Header("번쩍임 (DOColor)")]
    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    private void Awake()
    {
        // SpriteRenderer를 찾고 원래 색을 기억해 둔다.
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 이전 색 Tween을 끊는다.
        _spriteRenderer.DOKill();

        // 번쩍임 색으로 바꾼 뒤 원래 색으로 되돌린다.
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}
