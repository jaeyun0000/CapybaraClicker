// 오늘 출석 보상을 받는다: 받을 수 있는지 확인 → 보상 읽어 두기 → 기록·저장 → 지급 순서로 출석과 재화 두 매니저를 엮는 유스케이스.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 오늘 받을 수 있는지만 묻는다.
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 하지 않는다.
        if (!CanExecute())
        {
            return false;
        }

        // 기록하면 오늘 칸이 바뀌므로 보상을 먼저 읽어 둔다.
        Currency reward = AttendanceManager.Instance.GetTodayReward();

        // 수령을 기록하고 저장한다. 실패하면 지급하지 않는다.
        if (!AttendanceManager.Instance.TryClaim())
        {
            return false;
        }

        // 읽어 둔 보상을 지급한다.
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
