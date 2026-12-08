using System;

// 기기 시계의 로컬 날짜를 오늘로 알려 주는 일반 클래스.
public class DeviceDateProvider : IDateProvider
{
    // 기기 시계의 로컬 날짜(시각 없이 날짜만)
    public DateTime Today => DateTime.Now.Date;
}
