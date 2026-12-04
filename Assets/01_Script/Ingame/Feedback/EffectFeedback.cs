using UnityEngine;

// 손으로 누를 때 누른 자리에 이펙트 프리팹을 만들어 띄우는 피드백.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("이펙트 프리팹 (재생이 끝나면 스스로 사라진다)")]
    [SerializeField] private GameObject _effectPrefab;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}: EffectPrefab이 비어 있습니다.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 손으로 누른 클릭이 아니면 이펙트를 띄우지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 프리팹이 없으면 만들 수 없으니 오류를 남기고 끝낸다.
        if (_effectPrefab == null)
        {
            Debug.LogError($"{name}: EffectPrefab이 없어 이펙트를 띄우지 못했습니다.", this);
            return;
        }

        // 누른 자리에 이펙트를 만든다.
        Instantiate(_effectPrefab, clickInfo.HitPosition, Quaternion.identity);
    }
}
