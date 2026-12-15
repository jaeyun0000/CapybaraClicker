// 출석 보상 한 줄(재화 종류와 금액)을 읽는 약속. SO의 기획 값과 서버가 보낸 값이 함께 지킨다.
public interface IAttendanceRewardData
{
    // 재화 종류
    CurrencyType Type { get; }

    // 금액
    double Amount { get; }
}
