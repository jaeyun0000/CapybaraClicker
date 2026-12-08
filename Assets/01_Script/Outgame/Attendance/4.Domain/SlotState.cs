// 출석 칸 하나의 상태. 받은 칸 / 오늘 받을 칸 / 아직 날이 오지 않은 칸.
public enum SlotState
{
    // 받은 칸
    Done,
    // 오늘 받을 칸
    Ready,
    // 아직 날이 오지 않은 칸
    Wait
}
