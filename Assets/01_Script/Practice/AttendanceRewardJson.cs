using System;
using System.Collections.Generic;

// 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class AttendanceRewardJson
{
    public int day;
    public string type;
    public int amount;
}

// 출석 보상표 전체. 서버가 보낸 목록을 {"rewards": [...]}로 감싸 이 클래스로 읽는다
[Serializable]
public class AttendanceRewardJsonTable
{
    public List<AttendanceRewardJson> rewards;
}
