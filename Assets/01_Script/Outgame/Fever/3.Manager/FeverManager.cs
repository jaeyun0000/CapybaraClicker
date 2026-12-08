using System;
using UnityEngine;

// 피버 기획 값을 검사해 피버 상태를 들고, 손 클릭과 흐른 시간으로 바뀐 상태를 알리며, 지금 대미지 배율을 내보내는 싱글톤 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    private Fever _fever;

    // 손 클릭이 모였을 때, 피버 중 매 프레임, 피버가 끝나는 프레임에 낸다.
    public event Action<IReadOnlyFever> OnFeverChanged;

    // 지금 대미지에 곱할 값. 엔티티의 DamageMultiplier를 그대로 돌려준다
    public double DamageMultiplier => _fever.DamageMultiplier;

    protected override void OnAwake()
    {
        // 기획 값이 연결되지 않았으면 피버를 시작할 수 없다.
        if (_spec == null)
        {
            throw new InvalidOperationException("피버 기획 값이 연결되지 않았습니다.");
        }

        // 기획 값이 규칙에 맞는지 검사한다. 틀리면 예외가 그대로 올라간다.
        _spec.Validate();

        // 검사한 기획 값으로 피버 상태를 만든다.
        _fever = new Fever(_spec);
    }

    public IReadOnlyFever Get()
    {
        // 피버 상태를 읽기 전용으로 돌려준다.
        return _fever;
    }

    public void AddClick()
    {
        // 손 클릭을 모으지 못했으면 알리지 않는다.
        if (!_fever.AddClick())
        {
            return;
        }

        // 모았으면 바뀐 상태를 알린다.
        OnFeverChanged?.Invoke(_fever);
    }

    private void Update()
    {
        // 피버가 아니면 시간이 흘러도 바뀐 것이 없으니 알리지 않는다.
        if (!_fever.Tick(Time.deltaTime))
        {
            return;
        }

        // 피버 중이거나 이번 프레임에 피버가 끝났으면 바뀐 상태를 알린다.
        OnFeverChanged?.Invoke(_fever);
    }
}
