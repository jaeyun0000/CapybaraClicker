using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elpsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        AutoHit();
    }

    // 간격이 지나면 카피바라를 한 번 때린다.
    private void AutoHit()
    {
        // 카피바라가 없으면 아무것도 하지 않는다.
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 누적한다.
        _elpsed += Time.deltaTime;

        // 간격이 아직 안 지났으면 기다린다.
        if (_elpsed < _interval)
        {
            return;
        }

        // 시간을 초기화하고 자동 파워, 카피바라 위치, 자동 클릭으로 때린다.
        _elpsed = 0f;
        _capybara.Hit(new ClickInfo(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto));
    }
}