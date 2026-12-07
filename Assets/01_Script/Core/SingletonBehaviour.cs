using UnityEngine;

// 상속한 컴포넌트를 씬에 하나만 남기고 Instance로 접근하게 한다.
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    // 자식 클래스가 재정의할 때는 base.Awake()를 먼저 불러 등록을 마친다.
    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자신을 제거한다.
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        // 자신을 인스턴스로 등록한다.
        _instance = (T)this;

        // 등록을 마친 뒤 자식 클래스의 초기화를 부른다.
        OnAwake();
    }

    private void OnDestroy()
    {
        // 자신이 등록된 인스턴스였으면 등록을 지운다.
        if (_instance == this)
        {
            _instance = null;
        }
    }

    // 자식 클래스는 Awake 대신 이 메서드를 재정의해 초기화한다.
    protected virtual void OnAwake()
    {
    }
}
