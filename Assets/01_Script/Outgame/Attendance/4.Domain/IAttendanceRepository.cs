// 출석 기록을 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IAttendanceRepository
{
    // 저장된 출석 기록을 돌려준다. 값이 없거나 읽을 수 없으면 처음 상태(0칸, 날짜 없음)다.
    Attendance Load();

    // 출석 기록(칸 수와 마지막 수령 날짜)을 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
