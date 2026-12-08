# 이슈 4. 빨간 점과 자동 열기

- 기준 문서: `issues.md` 이슈 4, `prd.md`
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)

## 1. 시그니처

이슈 4의 「만드는 것」만 다룬다. 수령 연출은 이슈 5에서 다룬다.

앞 이슈에서 만든 것(지금 코드에 있음을 확인했다, 그대로 쓴다):
- 이슈 1: `AttendanceReward`, `AttendanceRewardTableSO`, `AttendanceManager.GetReward(int day)`, `UI_AttendanceSlot.SetReward`, `UI_AttendancePopup`(`Open`, `Close`, `OnEnable`), `UI_AttendanceButton`(`_button`, `_popup`, `Start`에서 누르면 `_popup.Open`, `OnDestroy`에서 해제), `Assets/07_Data/AttendanceRewardTable.asset`
- 이슈 2: `Attendance`(`CanClaim`, `GetTodayDay`, `GetSlotState`), `IReadOnlyAttendance`, `SlotState`, `IDateProvider`, `DeviceDateProvider`, `IAttendanceRepository.Load()`, `PlayerPrefsAttendanceRepository.Load()`, `AttendanceManager`(`OnAwake`, `Get()`, `CanClaim`, `GetSlotState(int day)`), `UI_AttendanceSlot.SetState`, 팝업의 칸 상태·문구 그리기
- 이슈 3: `Attendance.TryClaim(DateTime today)`, `IAttendanceRepository.Save`, `PlayerPrefsAttendanceRepository.Save`, `AttendanceManager`(`event Action<IReadOnlyAttendance> OnAttendanceChanged`, `GetTodayReward()`, `TryClaim()`), `ClaimAttendanceUseCase`(`CanExecute`, `Execute`), `UI_AttendancePopup`(`_claimButton`, `Start`에서 `OnAttendanceChanged` 구독, `OnDestroy`에서 해제, `Refresh()`, `HandleAttendanceChanged`, `HandleClaimButtonClicked`)

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (이슈 3 코드에 더한다)
```csharp
// 출석 보상 표를 검사해 들고, 로그인한 계정의 출석 기록을 불러와 오늘 날짜로 판단하고, 수령을 기록·저장한 뒤 알리며, 앱이 돌아오면 다시 판정하라고 알리는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // (이슈 3 그대로) LoginSceneName, _rewardTable, _repository, _dateProvider, _attendance,
    // CanClaim, OnAwake, Get, GetSlotState, GetReward, GetTodayReward, TryClaim

    // 수령에 성공해 저장한 뒤, 그리고 앱이 포커스를 되찾을 때 한 번 낸다.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 앱이 포커스를 되찾으면(hasFocus가 true) 다시 판정하라고 OnAttendanceChanged를 한 번 낸다.
    private void OnApplicationFocus(bool hasFocus);
}
```
- 규칙(ADR-5):
  - `hasFocus`가 `false`면 아무것도 하지 않는다.
  - `true`면 날짜가 바뀌었는지 따지지 않고 `OnAttendanceChanged?.Invoke(_attendance)`를 한 번 낸다. 받는 화면이 `CanClaim`·`GetSlotState`로 다시 읽으므로, 오늘 날짜는 그때 `_dateProvider`가 새로 읽는다.
  - 저장하지 않는다. 기록은 바뀌지 않았다.
- Unity는 시작할 때도 `OnApplicationFocus(true)`를 부를 수 있다. 그때 이벤트가 한 번 더 나가도 화면이 같은 결과로 다시 그릴 뿐이라 막지 않는다(ADR-5 「같은 날이라도 결과가 같으므로 문제가 없다」).
- `event` 주석만 「앱 복귀 때도 낸다」로 고친다. 이벤트 이름과 모양은 이슈 3 그대로다(ADR-4).
- 실패하는 경우: 없음. 예외를 던지지 않는다.
- EditMode 테스트 대상이 아니다. Unity 생명주기이고 ADR-5 Consequences, PRD 6장이 Play로 확인한다고 정했다.

### `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` (이슈 1 코드에 더한다)
```csharp
// HUD 출석 버튼을 누르면 출석 창을 열고, 받을 보상이 있으면 빨간 점을 켜며, 시작할 때 받을 수 있으면 출석 창을 한 번 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;               // (이슈 1 그대로)
    [SerializeField] private UI_AttendancePopup _popup;    // (이슈 1 그대로)
    [SerializeField] private GameObject _redDot;           // AttendanceButton/RedDot

    private void Start();      // 버튼 연결(이슈 1) → OnAttendanceChanged 구독 → 빨간 점 그리기 → 받을 수 있으면 _popup.Open()
    private void OnDestroy();  // 버튼 연결 해제(이슈 1) + 이벤트 구독 해제

    // 출석 기록이 바뀌거나 다시 판정하라는 알림이 오면 빨간 점을 다시 그린다.
    private void HandleAttendanceChanged(IReadOnlyAttendance attendance);
}
```
- 빨간 점: `_redDot.SetActive(AttendanceManager.Instance.CanClaim)`. `Start`와 `HandleAttendanceChanged` 두 곳에서 쓰는 한 줄이라 메서드로 나누지 않는다(CLAUDE.md 「재사용할 때만 나눈다」, 한 줄이라 나눌 만큼의 재사용이 아니다).
  - UI가 매니저의 읽기 프로퍼티 `CanClaim`과 이벤트를 바로 쓴다(outgame 규칙 「참조 방향」의 예외, 이슈 「만드는 것」의 「빨간 점을 `CanClaim`으로」).
- 자동 열기: `Start`에서 `AttendanceManager.Instance.CanClaim`이 `true`면 `_popup.Open()`을 한 번 부른다. `Start`는 GameScene에 들어올 때 한 번만 돌므로 「한 번」이 지켜진다. 이벤트 처리에서는 창을 열지 않는다(닫은 뒤나 포커스가 돌아와도 다시 저절로 열리지 않는다).
- 순서: 구독 → 빨간 점 → 자동 열기. 매니저 `OnAwake`는 모든 `Start`보다 먼저 돌아 `_attendance`가 준비돼 있다. 창이 열리면 창의 `OnEnable`이 칸을 그리고, 창의 `Start`가 그 뒤 이벤트를 구독한다(이슈 3 그대로).
- 구독은 `Start`, 해제는 `OnDestroy`(outgame 규칙). 해제할 때 `AttendanceManager.Instance`가 `null`이면 건너뛴다(이슈 3 팝업과 같다).
- 로그인하지 않고 GameScene을 열면 매니저가 처음 상태(받을 수 있음)로 두고 LoginScene을 부른다. 그 프레임에 창이 열릴 수 있지만 곧 씬이 바뀌므로 따로 막지 않는다.
- 실패하는 경우: 없음. `_redDot`이나 `_popup`이 연결되지 않으면 `NullReferenceException`이 나는데, 이슈 1의 `_button`·`_popup`과 같이 Inspector 연결 누락으로 보고 따로 검사하지 않는다.

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (바꾸지 않는다)
- 열려 있는 동안 `OnAttendanceChanged`를 받아 `Refresh()`로 칸·문구·「보상 수령」 버튼을 다시 그리는 일은 이슈 3에서 만든 구독을 그대로 쓴다. 앱 복귀 때 매니저가 같은 이벤트를 내므로 새 코드가 없다.

### Unity 에디터 작업
- GameScene의 HUD 안 `AttendanceButton`에 붙은 `UI_AttendanceButton`(씬의 프리팹 인스턴스, 이슈 1과 같은 자리)의 `_redDot`에 자식 `RedDot`을 연결한다.

## 2. 테스트 시나리오

없음. 이 이슈의 EditMode 완료 조건은 「없음」이고, 새로 EditMode로 볼 것이 없다.

| 대상 | EditMode | 근거 |
| --- | --- | --- |
| 빨간 점과 자동 열기의 판단(`CanClaim`) | 하지 않는다 | 이슈 2의 `Attendance.CanClaim` 테스트가 이미 덮는다(이슈 4 완료 조건). |
| `AttendanceManager.OnApplicationFocus` | 하지 않는다 | Unity 생명주기다. 테스트용 초기화나 날짜 구현을 만들지 않는다(ADR-1, ADR-5 Consequences). |
| `UI_AttendanceButton`(구독, 빨간 점, 자동 열기) | 하지 않는다 | 매니저 싱글톤과 씬의 창이 있어야 동작하는 화면이다(이슈 2·3과 같은 근거). |

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 없음 | 없음 |

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 오늘 받을 보상이 있는 계정, When GameScene에 들어온다, Then 출석 창이 저절로 한 번 열리고, 출석 버튼에 빨간 점이 켜져 있다.
- [ ] Given 저절로 열린 창, When 받지 않고 닫는다, Then 창이 다시 저절로 열리지 않고, 빨간 점은 켜진 채 남는다.
- [ ] Given 빨간 점이 켜진 상태, When 출석 창에서 「보상 수령」을 누른다, Then 빨간 점이 꺼진다.
- [ ] Given 오늘 이미 받은 계정, When GameScene에 들어온다, Then 출석 창이 저절로 열리지 않고 빨간 점도 꺼져 있다.
- [ ] Given 오늘 이미 받고 빨간 점이 꺼진 상태, When 기기 날짜를 다음 날로 바꾼 뒤 Game 창을 다시 눌러 포커스를 돌려준다, Then 빨간 점이 켜진다. 출석 창이 열려 있었다면 다음 칸이 강조로 바뀌고 「보상 수령」을 누를 수 있게 된다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 조건 없음 |
| 시나리오 | OK | EditMode 0, Play 5 |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 구현 | OK | `AttendanceManager.OnApplicationFocus`, `UI_AttendanceButton`의 구독·빨간 점·자동 열기. 먼저 연결할 것 1 |
| Play | OK | 연결 1(`_redDot`), 통과 5 |
| 검증 | OK | Play 조건 5개 모두 코드 있음 |
| Refactor | OK | 고친 것 1(`CanClaim`을 한 번만 읽음), 건너뛴 것 1 |
| 커밋 | OK | 이 커밋 |

### Play 확인 결과

연결: GameScene `HUD/TopBar/AttendanceButton`의 `_redDot` → 자식 `RedDot`(HUD 프리팹 인스턴스의 씬 오버라이드). 테스트 계정은 `tdd-loop-4a`, `4b@test.local`이다.

- [x] 받을 보상이 있으면 GameScene에 들어올 때 창이 한 번 열리고 빨간 점이 켜진다
- [x] 받지 않고 닫으면 다시 열리지 않고 빨간 점은 켜진 채 남는다
- [x] 수령하면 빨간 점이 꺼진다
- [x] 오늘 받은 계정은 창이 열리지 않고 빨간 점도 꺼져 있다
- [x] 다음 날 판정으로 바뀐 뒤 포커스가 돌아오면 빨간 점이 켜지고, 열린 창은 4일차 강조와 수령 가능으로 바뀐다(대체 방법, 아래 참고)

### Play로 확인 (사람이 볼 것)

- [ ] 마지막 조건을 실제 방법으로 한 번 더 본다: Windows 날짜를 다음 날로 바꾸고 Game 창(또는 빌드)의 포커스를 다른 창으로 옮겼다가 돌려준다. 자동 확인에서는 Editor가 이미 포커스 상태라 포커스 이벤트가 나지 않았다. 그래서 메모리의 기록을 어제 날짜로 바꾸고 `OnApplicationFocus(true)`를 리플렉션으로 직접 불렀다.
