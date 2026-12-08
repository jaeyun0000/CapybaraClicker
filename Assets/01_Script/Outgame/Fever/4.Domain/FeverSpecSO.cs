using System;
using System.Collections.Generic;
using UnityEngine;

// 피버까지 클릭 수, 피버 시간, 대미지 배율을 담고, 값이 규칙에 맞는지 검사하는 피버 기획 값.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private int _clicksToFever;
    [SerializeField] private float _duration;
    [SerializeField] private double _damageMultiplier;

    // 게이지를 가득 채우는 손 클릭 수(기획 값 30)
    public int ClicksToFever => _clicksToFever;

    // 피버가 이어지는 시간(초, 기획 값 10)
    public float Duration => _duration;

    // 피버 중 대미지에 곱하는 값(기획 값 2)
    public double DamageMultiplier => _damageMultiplier;

    public void Validate()
    {
        // 틀린 곳을 모두 모은다.
        List<string> errors = new List<string>();

        // 피버까지 클릭 수는 1 이상이어야 한다.
        if (_clicksToFever < 1)
        {
            errors.Add($"피버까지 클릭 수는 1 이상이어야 합니다(지금 값: {_clicksToFever})");
        }

        // 피버 시간은 0보다 커야 한다(NaN도 여기서 걸린다).
        if (!(_duration > 0))
        {
            errors.Add($"피버 시간은 0보다 커야 합니다(지금 값: {_duration})");
        }

        // 대미지 배율은 1 이상이어야 한다(NaN도 여기서 걸린다).
        if (!(_damageMultiplier >= 1))
        {
            errors.Add($"대미지 배율은 1 이상이어야 합니다(지금 값: {_damageMultiplier})");
        }

        // 틀린 곳이 있으면 에셋 이름과 함께 한 예외로 알린다.
        if (errors.Count > 0)
        {
            throw new InvalidOperationException($"피버 기획 값 '{name}'이 잘못됐습니다.\n{string.Join("\n", errors)}");
        }
    }
}
