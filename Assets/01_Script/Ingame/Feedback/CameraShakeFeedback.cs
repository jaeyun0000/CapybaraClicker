using DG.Tweening;
using UnityEngine;

// 손으로 누를 때 메인 카메라를 짧게 흔드는 연출 컴포넌트.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.12f;
    [SerializeField] private int _shakeVibrato = 10;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 이 씬의 메인 카메라를 한 번 찾는다.
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: Main Camera를 찾지 못했다.", this);
            return;
        }

        // 카메라 Transform과 원래 위치를 기억해 둔다.
        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    private void OnDisable()
    {
        // 카메라가 없으면 할 일이 없다.
        if (_cameraTransform == null)
        {
            return;
        }

        // 흔드는 도중에 꺼지면 카메라를 원래 자리로 돌려놓는다.
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 손으로 누른 클릭이 아니면 흔들지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카메라를 못 찾았으면 건너뛴다(오류는 Awake에서 이미 알렸다).
        if (_cameraTransform == null)
        {
            return;
        }

        // 이전 흔들기를 끊고 원래 위치에서 다시 시작한다.
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;

        // 카메라를 흔든다.
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}
