using System;
using System.Collections.Generic;

// 서버가 보낸 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class AttendanceRewardDTO : IAttendanceRewardData
{
    public int day;
    public string type;
    public int amount;

    // "Gem" 같은 글자를 재화 종류로 바꾼다. 모르는 이름이면 예외로 알린다
    CurrencyType IAttendanceRewardData.Type
    {
        get
        {
            if (Enum.TryParse(type, out CurrencyType result) && result != CurrencyType.Count && Enum.IsDefined(typeof(CurrencyType), result))
            {
                return result;
            }

            throw new InvalidOperationException($"{day}일차: 알 수 없는 재화 종류입니다(지금 값: {type})");
        }
    }

    // 금액
    double IAttendanceRewardData.Amount => amount;
}

// 서버가 보낸 출석 보상 테이블 전체. 서버가 rewards라는 이름으로 보낸 목록이 담긴다
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}
