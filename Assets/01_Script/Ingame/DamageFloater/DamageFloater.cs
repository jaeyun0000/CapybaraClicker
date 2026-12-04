using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

// 클릭 지점에 대미지 숫자를 띄워 올리고 흐리게 지운 뒤 풀로 돌아가는(풀이 없으면 지워지는) 플로터.
public class DamageFloater : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("색과 크기")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("연출 시간")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _startScaleRatio = 0.3f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _fadeDelay = 0.4f;

    private Sequence _sequence;
    private IObjectPool<DamageFloater> _pool;

    public void SetPool(IObjectPool<DamageFloater> pool)
    {
        // 연출이 끝나면 돌아갈 풀을 기억한다.
        _pool = pool;
    }

    public void Show(ClickInfo clickInfo)
    {
        // 이전 Tween이 남아 있으면 끊는다.
        KillSequence();

        // 맞은 위치에 놓고 대미지를 "+숫자"로 적는다.
        transform.position = clickInfo.HitPosition;
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();

        // 클릭 종류에 따라 색과 목표 크기를 고른다.
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 시작 상태(불투명, 작은 크기)로 맞춘다.
        color.a = 1f;
        _damageText.color = color;
        transform.localScale = Vector3.one * targetScale * _startScaleRatio;

        // 튀어나옴, 위로 오름, 흐려짐을 한 Sequence에 같은 시작 시각 기준으로 넣는다.
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeDelay);
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(clickInfo.HitPosition.y + _riseDistance, _riseDuration).SetEase(Ease.Linear));
        _sequence.Insert(_fadeDelay, DOTween.ToAlpha(() => _damageText.color, value => _damageText.color = value, 0f, fadeDuration));

        // 연출이 끝나면 풀로 돌아간다.
        _sequence.OnComplete(Finish);
    }

    private void Finish()
    {
        // 끝난 Sequence를 비운다.
        _sequence = null;

        // 풀에서 나왔으면 풀로 돌려보내고, 아니면 오브젝트를 지운다.
        if (_pool != null)
        {
            _pool.Release(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다.
        KillSequence();
    }

    // 진행 중인 Sequence를 끊고 비운다.
    private void KillSequence()
    {
        if (_sequence != null && _sequence.IsActive())
        {
            _sequence.Kill();
        }

        _sequence = null;
    }
}
