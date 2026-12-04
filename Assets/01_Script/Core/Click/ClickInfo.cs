using UnityEngine;

// 클릭 한 번의 결과(대미지, 맞은 위치, 종류)를 담는 읽기 전용 값.
public readonly struct ClickInfo
{
    // 이번 클릭이 준 대미지
    public double Damage { get; }

    // 클릭이 맞은 월드 좌표
    public Vector2 HitPosition { get; }

    // 손으로 누른 클릭인지 오리의 자동 공격인지
    public ClickType ClickType { get; }

    public ClickInfo(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 생성할 때 받은 값을 그대로 채운다.
        Damage = damage;
        HitPosition = hitPosition;
        ClickType = clickType;
    }
}
