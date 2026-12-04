using UnityEngine;

// 맞은 자리 근처에 대미지 숫자(DamageFloater)를 만들어 띄우는 연출 컴포넌트.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("위치 흩뿌리기")]
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.15f;

    private void Awake()
    {
        // 필수 프리팹 칸이 비어 있으면 시작할 때 알린다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 연결되지 않았다.", this);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 프리팹이 없으면 만들 수 없으니 오류를 남기고 끝낸다.
        if (_damageFloaterPrefab == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 없어 숫자를 띄우지 못했다.", this);
            return;
        }

        // 맞은 자리에 작은 랜덤 오프셋을 더한다.
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        Vector2 position = clickInfo.HitPosition + offset;

        // 바뀐 위치를 담은 ClickInfo로 플로터를 만들고 띄운다.
        ClickInfo shifted = new ClickInfo(clickInfo.Damage, position, clickInfo.ClickType);
        DamageFloater floater = Instantiate(_damageFloaterPrefab, position, Quaternion.identity);
        floater.Show(shifted);
    }
}
