using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

// 손으로 누를 때 누른 자리에 이펙트를 풀에서 꺼내 재생하고, 재생이 끝나면 풀로 돌려보내는 피드백.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 프리팹 (루트나 자식에 ParticleSystem)")]
    [SerializeField] private GameObject _effectPrefab;

    [Header("풀 크기")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private ObjectPool<ParticleSystem> _pool;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}: EffectPrefab이 비어 있습니다.", this);
            return;
        }

        // 프리팹에 ParticleSystem이 없으면 끝났는지 알 수 없으므로 알린다.
        if (_effectPrefab.GetComponentInChildren<ParticleSystem>(true) == null)
        {
            Debug.LogError($"{name}: EffectPrefab에 ParticleSystem이 없습니다.", this);
            return;
        }

        // 켜기는 위치를 옮긴 뒤 PlayFeedback에서 하고, 돌려받을 때 끄고, 넘치면 지우는 풀을 만든다.
        // 씬이 닫힐 때는 이펙트가 먼저 지워질 수 있으므로, 이미 사라졌으면 건너뛴다.
        _pool = new ObjectPool<ParticleSystem>(
            CreateEffect,
            null,
            effect => effect.gameObject.SetActive(false),
            effect =>
            {
                if (effect != null)
                {
                    Destroy(effect.gameObject);
                }
            },
            true,
            _defaultCapacity,
            _maxSize);
    }

    private void OnDestroy()
    {
        // 풀에 남아 있는 이펙트를 지운다.
        _pool?.Clear();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 손으로 누른 클릭이 아니면 이펙트를 띄우지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 프리팹이 없거나 잘못됐으면 오류를 남기고 끝낸다.
        if (_pool == null)
        {
            Debug.LogError($"{name}: EffectPrefab이 없어 이펙트를 띄우지 못했습니다.", this);
            return;
        }

        // 풀에서 꺼내 누른 자리로 옮긴 뒤 켠다.
        ParticleSystem effect = _pool.Get();
        effect.transform.position = clickInfo.HitPosition;
        effect.gameObject.SetActive(true);

        // 남은 입자를 지우고 자식 파티클까지 처음부터 다시 재생한다.
        effect.Clear(true);
        effect.Play(true);

        // 재생이 끝나면 풀로 돌려보낸다.
        StartCoroutine(ReleaseWhenFinished(effect));
    }

    private ParticleSystem CreateEffect()
    {
        // 새 이펙트를 꺼진 상태로 만든다.
        GameObject effectObject = Instantiate(_effectPrefab);
        effectObject.SetActive(false);

        // 재생이 끝나도 스스로 지워지지 않게 해서 풀로 돌려받을 수 있게 한다.
        foreach (ParticleSystem particle in effectObject.GetComponentsInChildren<ParticleSystem>(true))
        {
            ParticleSystem.MainModule main = particle.main;
            main.stopAction = ParticleSystemStopAction.None;
        }

        // 루트에 ParticleSystem이 없으면 자식의 것을 쓴다.
        if (!effectObject.TryGetComponent(out ParticleSystem effect))
        {
            effect = effectObject.GetComponentInChildren<ParticleSystem>(true);
        }

        return effect;
    }

    private IEnumerator ReleaseWhenFinished(ParticleSystem effect)
    {
        // 자식 파티클까지 모두 끝날 때까지 기다린다.
        yield return new WaitWhile(() => effect.IsAlive(true));

        // 풀로 돌려보낸다.
        _pool.Release(effect);
    }
}
