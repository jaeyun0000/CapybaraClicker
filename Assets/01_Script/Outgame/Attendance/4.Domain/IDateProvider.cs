using System;

// 오늘 날짜를 알려 주는 약속. 기기 시계인지 서버인지는 구현이 정한다.
public interface IDateProvider
{
    // 오늘 날짜(시각 없이 날짜만)
    DateTime Today { get; }
}
