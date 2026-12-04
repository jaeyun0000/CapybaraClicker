using UnityEngine;

// 피치를 무작위로 바꿔 AudioSource의 효과음을 재생하는 연출 컴포넌트.
[RequireComponent(typeof(AudioSource))]
public class SoundFeedback : MonoBehaviour, IFeedback
{
    [Header("피치 범위")]
    [SerializeField] private float _minPitch = 0.9f;
    [SerializeField] private float _maxPitch = 1.1f;

    private AudioSource _audioSource;

    private void Awake()
    {
        // AudioSource를 찾아 담아 둔다.
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 피치를 최소와 최대 사이에서 뽑는다.
        _audioSource.pitch = Random.Range(_minPitch, _maxPitch);

        // AudioSource의 clip을 한 번 재생한다.
        _audioSource.PlayOneShot(_audioSource.clip);
    }
}
