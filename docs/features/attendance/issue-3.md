# 이슈 3. 보상 수령하기

- 기준 문서: `issues.md` 이슈 3, `prd.md`
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)

## 1. 시그니처

이슈 3의 「만드는 것」만 다룬다. 빨간 점·자동 열기·`OnApplicationFocus`는 이슈 4, 수령 연출은 이슈 5에서 다룬다.

앞 이슈에서 만든 것(지금 코드에 있음을 확인했다, 그대로 쓴다):
- 이슈 1: `AttendanceReward`, `AttendanceRewardTableSO`(`DayCount`, `Validate()`, `GetReward(int day)`), `AttendanceManager.GetReward(int day)`, `UI_AttendanceSlot.SetReward`, `UI_AttendancePopup`(`Open`, `Close`, `OnEnable`), `UI_AttendanceButton`, `Assets/07_Data/AttendanceRewardTable.asset`
- 이슈 2: `Attendance`(생성자, `CanClaim`, `GetTodayDay`, `GetSlotState`), `IReadOnlyAttendance`, `SlotState`, `IDateProvider`, `DeviceDateProvider`, `IAttendanceRepository.Load()`, `PlayerPrefsAttendanceRepository`(생성자, `Load()`, `GetKey`), `AttendanceManager`(`OnAwake`의 로그인 확인·저장소·`Load`·`DeviceDateProvider`, `Get()`, `CanClaim`, `GetSlotState(int day)`), `UI_AttendanceSlot.SetState`, `UI_AttendancePopup`의 칸 상태·문구(`_messageText`) 그리기

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` (이슈 2 코드에 더한다)
```csharp
// 받은 칸 수와 마지막 수령 날짜를 들고, 오늘 날짜를 받아 받을 수 있는지·오늘 칸·칸 상태를 계산하고 수령을 기록하는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    // (이슈 2 그대로) ClaimedCount, LastClaimDate, 생성자, CanClaim, GetTodayDay, GetSlotState

    // 오늘 받을 수 있으면 오늘 칸을 받은 것으로 기록한다.
    public bool TryClaim(DateTime today);
}
```
- 규칙(ADR-3·4, spec-fixed 1·5장):
  - `CanClaim(today)`가 `false`면 아무것도 바꾸지 않고 `false`.
  - 받을 수 있으면 `ClaimedCount`를 `GetTodayDay()`로 바꾼다(7이면 1, 아니면 +1). `LastClaimDate`는 `today.Date`(날짜만)로 바꾼다. `true`.
  - 앞선 날(시계 조작)도 `CanClaim`이 `true`이므로 받는다(이슈 2 경계 10과 같은 규칙).
- `IReadOnlyAttendance`에는 넣지 않는다. 상태를 바꾸는 메서드라 매니저만 부른다(ADR-3).
- 실패하는 경우:
  - `TryClaim`: 오늘 이미 받았으면(`today.Date == LastClaimDate`) → `false`, 칸 수와 날짜는 그대로. 예외는 던지지 않는다(`Upgrade.TryLevelUp`과 같은 모양).
- 테스트가 값을 넣는 방법: 생성자로 바로 만든다. 예: `new Attendance(3, new DateTime(2026, 12, 10))`. 오늘 날짜는 인자로 넘긴다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` (이슈 2 코드에 더한다)
```csharp
// 출석 기록을 읽고 쓰는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IAttendanceRepository
{
    // (이슈 2 그대로)
    Attendance Load();

    // 출석 기록(칸 수와 마지막 수령 날짜)을 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
```
- ADR-8의 약속 모양 그대로다.

### `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` (이슈 2 코드에 더한다)
```csharp
// 출석 기록을 계정(이메일)마다 PlayerPrefs에 저장하고 읽는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // (이슈 2 그대로) 키 상수, DateFormat, _email, 생성자, Load, GetKey

    public void Save(IReadOnlyAttendance attendance);
}
```
- 규칙(ADR-8):
  - `{email}_Attendance_ClaimedCount`에 `ClaimedCount`를 `SetInt`한다.
  - `LastClaimDate`가 있으면 `{email}_Attendance_LastClaimDate`에 `yyyy-MM-dd`(InvariantCulture)로 `SetString`한다. `null`이면 그 키를 `DeleteKey`한다(ADR-8 「한 번도 안 받았으면 키를 두지 않는다」).
  - 마지막에 `PlayerPrefs.Save()`를 한 번 부른다.
- 실패하는 경우:
  - `Save`: `attendance`가 `null`이면 `ArgumentNullException`(매개변수 `attendance`, 메시지 「저장할 출석 기록이 없습니다.」). 저장할 것이 없는데 조용히 넘어가면 기록이 남지 않은 이유를 알 수 없어서 예외로 정한다.
- 테스트가 값을 넣는 방법: 테스트 전용 이메일(`attendance-test@clicker.dev`, 계정 분리 확인에는 `attendance-test-b@clicker.dev`도)로 저장소를 만들고 `new Attendance(...)`를 넘긴다. 저장된 값은 `PlayerPrefs.GetInt` / `GetString` / `HasKey`로 바로 보거나 새 저장소의 `Load()`로 읽는다. `SetUp`과 `TearDown`에서 쓰는 키를 모두 `PlayerPrefs.DeleteKey`로 지운다(이슈 2 저장소 테스트와 같다).

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (이슈 2 코드에 더한다)
```csharp
// 출석 보상 표를 검사해 들고, 로그인한 계정의 출석 기록을 불러와 오늘 날짜로 판단하고, 수령을 기록·저장한 뒤 알리는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // (이슈 2 그대로) LoginSceneName, _rewardTable, _repository, _dateProvider, _attendance, CanClaim, OnAwake, Get, GetSlotState, GetReward

    // 수령에 성공해 저장한 뒤 한 번 낸다. 다시 판정할 때(이슈 4)도 같은 이벤트를 쓴다.
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 받을 칸(GetTodayDay)의 보상
    public Currency GetTodayReward();

    // 오늘 날짜로 수령을 기록하고 저장한 뒤 알린다.
    public bool TryClaim();
}
```
- `GetTodayReward`: `_rewardTable.GetReward(_attendance.GetTodayDay())`. 받을 수 없는 날에도 `GetTodayDay()`번째 칸의 보상을 돌려준다(받을 수 있는지는 유스케이스가 먼저 묻는다).
- `TryClaim` 순서(ADR-4, 「만드는 것」): `_attendance.TryClaim(_dateProvider.Today)`가 `false`면 `false` → 기록 성공 → `_repository?.Save(_attendance)`(로그인 전이라 저장소가 없으면 저장하지 않는다, `UpgradeManager.TryLevelUp`과 같다) → `OnAttendanceChanged?.Invoke(_attendance)` → `true`.
- 실패하는 경우:
  - `GetTodayReward`: 실패하지 않는다(`GetTodayDay()`는 항상 1~7).
  - `TryClaim`: 오늘 이미 받았으면 → `false`, 저장도 이벤트도 없다.
- EditMode 테스트 대상이 아니다(근거는 「2. 테스트 시나리오」의 표). Play로 확인한다.

### `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` (새 파일)
```csharp
// 오늘 출석 보상을 받는다: 받을 수 있는지 확인 → 보상 읽어 두기 → 기록·저장 → 지급 순서로 출석과 재화 두 매니저를 엮는 유스케이스.
public class ClaimAttendanceUseCase
{
    // 오늘 받을 수 있는지만 묻는다. 값을 바꾸지 않는다.
    public bool CanExecute();

    // 순서대로 수령을 처리한다. 받았으면 true.
    public bool Execute();
}
```
- `CanExecute`: `AttendanceManager.Instance.CanClaim`만 돌려준다(ADR-4).
- `Execute` 순서(ADR-4, spec-fixed 6장):
  1. `CanExecute()`가 `false`면 `false`.
  2. `Currency reward = AttendanceManager.Instance.GetTodayReward()`로 보상을 읽어 둔다.
  3. `AttendanceManager.Instance.TryClaim()`이 `false`면 `false`(지급하지 않는다).
  4. `CurrencyManager.Instance.Add(reward)`로 지급하고 `true`.
- 반환 타입 `bool`은 `PurchaseUpgradeUseCase.Execute`와 같은 모양이다.
- 실패하는 경우:
  - `Execute`: 받을 수 없으면(오늘 이미 받음, 같은 프레임에 두 번 누름의 두 번째) → `false`, 기록·저장·지급 모두 없다.
- EditMode 테스트 대상이 아니다(근거는 아래 표). Play로 확인한다.

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (이슈 2 코드에 더한다)
```csharp
// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상과 칸 상태, 안내 문구를 그리고, 「보상 수령」 버튼으로 오늘 보상을 받는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    // (이슈 2 그대로) 문구 상수, _slots, _closeButton, _effects, _goldIcon, _gemIcon, _messageText, Open, Close

    [SerializeField] private Button _claimButton;   // ClaimButton

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake();      // 닫기(이슈 1) + 「보상 수령」 버튼 연결
    private void Start();      // AttendanceManager.OnAttendanceChanged 구독
    private void OnDestroy();  // 버튼 연결 해제 + 이벤트 구독 해제
    private void OnEnable();   // 연출 끄기(이슈 1) → Refresh()

    // 7칸의 보상·상태, 안내 문구, 「보상 수령」 버튼 켜짐을 그린다. OnEnable과 이벤트 둘에서 쓴다.
    private void Refresh();

    // 출석 기록이 바뀌면 다시 그린다.
    private void HandleAttendanceChanged(IReadOnlyAttendance attendance);

    // 「보상 수령」을 누르면 유스케이스로 처리한다.
    private void HandleClaimButtonClicked();
}
```
- `Refresh`: 이슈 2의 `OnEnable` 그리기(칸 보상·상태, 문구)에 `_claimButton.interactable = _claimUseCase.CanExecute()`를 더한다. `OnEnable`과 이벤트 처리 두 곳에서 쓰므로 나눈다(CLAUDE.md 「재사용할 때만 나눈다」). 연출 끄기는 `OnEnable`에만 둔다(이슈 5에서 수령 성공 뒤 연출을 켜야 하므로 다시 그릴 때 끄지 않는다).
- `HandleClaimButtonClicked`: `_claimUseCase.Execute()`만 부른다. 성공하면 매니저가 `OnAttendanceChanged`를 내고, 받은 창이 `Refresh`로 칸·문구·버튼을 다시 그린다. 창은 닫지 않는다(PRD 4장).
- 이벤트 구독은 `Start` / `OnDestroy`(outgame 규칙). 창은 처음 켜질 때 `Start`가 돌고, 그 뒤 꺼져 있는 동안 이벤트가 와도 다음 `OnEnable`이 다시 그리므로 결과가 같다. 이슈 4가 이 구독을 그대로 쓴다.
- 실패하는 경우: 없음. 받을 수 없을 때 누르면 `Execute`가 `false`를 돌려주고 아무 일도 없다.

### Unity 에디터 작업
- GameScene의 `UI_AttendancePopup`(씬의 프리팹 인스턴스, 이슈 2와 같은 자리)에 `ClaimButton`을 `_claimButton`으로 연결한다.

## 2. 테스트 시나리오

테스트 파일:
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (엔티티 `Attendance.TryClaim`, 기존 파일에 더한다)
- `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` (저장소 `Save`, 기존 파일에 더한다)

날짜는 모두 2026년이다(12/10 = 2026-12-10). 이슈 2의 시나리오 번호와 섞이지 않게 이 문서 안에서 1부터 센다.

### EditMode로 확인할 수 있는 것과 없는 것

| 대상 | EditMode | 근거 |
| --- | --- | --- |
| `Attendance.TryClaim` | 한다 | 엔티티 규칙이고 날짜를 인자로 받는다(ADR-4, PRD 6장). |
| `PlayerPrefsAttendanceRepository.Save`(와 `Load` 왕복) | 한다 | 일반 클래스이고 이슈 2 저장소 테스트와 같은 방법(테스트 이메일의 PlayerPrefs 키)으로 본다. |
| `AttendanceManager.GetTodayReward`, `TryClaim`, `OnAttendanceChanged` | 하지 않는다 | `OnAwake`(Unity 생명주기)와 `AccountManager`, `SceneManager`, 기기 시계에 기댄다. 날짜·저장소를 넣는 테스트용 초기화나 테스트용 날짜 구현은 만들지 않는다(ADR-1 「테스트용 날짜 구현은 만들지 않는다」). 매니저의 기록 규칙은 엔티티 `TryClaim`을, 저장은 저장소 `Save`를 그대로 부르므로 아래 시나리오가 덮는다. 저장 뒤 이벤트를 내는지는 「4. Play로 확인」에서 칸·문구가 바로 다시 그려지는지로 본다. |
| `ClaimAttendanceUseCase.CanExecute` / `Execute`(수령 순서) | 하지 않는다 | `AttendanceManager.Instance`와 `CurrencyManager.Instance` 두 싱글톤을 엮는다. PRD 맨 위 「정의서와 다른 곳」이 「수령 순서는 매니저 두 개를 엮는 일이라 EditMode 테스트로 확인하지 않는다. Play로 확인한다」고 정했고, ADR-4 Consequences와 6장도 같다. 순서는 Play 조건 「3일차를 수령하면 골드 1,000,000, 4일차 보상(젬 50)이 나가지 않는다」로 본다. |
| `UI_AttendancePopup`(버튼 켜고 끄기, 누르기, 이벤트로 다시 그리기) | 하지 않는다 | 매니저 싱글톤과 유스케이스가 있어야 동작한다(이슈 2와 같은 근거). 「4. Play로 확인」에서 본다. |

### 정상
- [x] [정상 1] Attendance.TryClaim — 0칸, 날짜 없음, 12/10에 수령하면 true이고 ClaimedCount는 1, LastClaimDate는 12/10이다
- [x] [정상 2] Attendance.TryClaim — 3칸, 마지막 수령 12/10, 며칠 지난 12/15에 수령하면 true이고 ClaimedCount는 4, LastClaimDate는 12/15이다(빠진 날이 있어도 1일차로 돌아가지 않는다)
- [x] [정상 3] Attendance.TryClaim — 6칸, 마지막 수령 12/10, 12/11에 수령하면 true이고 ClaimedCount는 7, LastClaimDate는 12/11이다
- [x] [정상 4] PlayerPrefsAttendanceRepository.Save — 3칸, 마지막 수령 12/10을 저장하면 칸 수 키는 3, 날짜 키는 「2026-12-10」이다
- [x] [정상 5] PlayerPrefsAttendanceRepository.Save — 3칸, 마지막 수령 12/10을 저장한 뒤 같은 이메일의 새 저장소로 Load하면 ClaimedCount 3, LastClaimDate 12/10이고 경고가 없다

### 경계
- [x] [경계 1] Attendance.TryClaim — 6칸, 마지막 수령 12/10, 12/11에 수령한 뒤 12/11로 칸 상태를 물으면 1~7일차 모두 Done이다
- [x] [경계 2] Attendance.TryClaim — 7칸, 마지막 수령 12/10, 12/11에 수령하면 true이고 ClaimedCount는 1(새 바퀴), LastClaimDate는 12/11이다
- [x] [경계 3] Attendance.TryClaim — 0칸, 날짜 없음, 12/10 23:59(시각 있음)에 수령하면 LastClaimDate는 12/10 00:00(날짜만)이다
- [x] [경계 4] Attendance.TryClaim — 3칸, 마지막 수령 12/10, 앞선 날 12/5에 수령하면 true이고 ClaimedCount는 4, LastClaimDate는 12/5이다(시계 조작은 막지 않는다)
- [x] [경계 5] PlayerPrefsAttendanceRepository.Save — 7칸(끝), 마지막 수령 12/10을 저장한 뒤 새 저장소로 Load하면 ClaimedCount 7, LastClaimDate 12/10이고 경고가 없다
- [x] [경계 6] PlayerPrefsAttendanceRepository.Save — 날짜 키에 「2026-12-09」가 있는 상태에서 0칸, 날짜 없음을 저장하면 칸 수 키는 0이고 날짜 키는 없다(HasKey가 false)
- [x] [경계 7] PlayerPrefsAttendanceRepository.Save — A 이메일 저장소에 3칸, 12/10을 저장한 뒤 기록이 없는 B 이메일 저장소로 Load하면 ClaimedCount 0, LastClaimDate null이다(계정마다 따로 저장)

### 예외
- [x] [예외 1] Attendance.TryClaim — 1칸, 마지막 수령 12/10, 같은 날 12/10에 다시 수령하면 false이고 ClaimedCount는 1, LastClaimDate는 12/10 그대로다
- [x] [예외 2] Attendance.TryClaim — 0칸, 날짜 없음, 12/10에 수령한 뒤 같은 12/10에 한 번 더 수령하면 두 번째는 false이고 ClaimedCount는 1 그대로다
- [x] [예외 3] PlayerPrefsAttendanceRepository.Save — null을 넘기면 ArgumentNullException이 난다

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 처음 출석하는 상태(0칸, 날짜 없음), When 12/10에 수령한다, Then 성공하고, 칸 수는 1, 마지막 수령 날짜는 12/10이다 | 정상 1 |
| Given 1칸을 받고 마지막 수령 날짜가 12/10인 상태, When 같은 날(12/10)에 다시 수령한다, Then 실패하고 칸 수와 날짜가 그대로다 | 예외 1 |
| Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 12/15에 수령한다, Then 성공하고 칸 수는 4, 마지막 수령 날짜는 12/15다 | 정상 2 |
| Given 6칸을 받고 마지막 수령 날짜가 12/10인 상태, When 12/11에 수령한다, Then 성공하고, 칸 수는 7이며 그날은 일곱 칸 모두 Done이다 | 정상 3, 경계 1 |
| Given 7칸을 받고 마지막 수령 날짜가 12/10인 상태, When 12/11에 수령한다, Then 성공하고, 칸 수는 1이 되며(새 바퀴), 마지막 수령 날짜는 12/11이다 | 경계 2 |

완료 조건 밖에서 더한 시나리오와 이유:
- 경계 3: `LastClaimDate`는 날짜만 든다(ADR-3)를 `TryClaim` 쪽에서도 확인한다.
- 경계 4: 앞선 날도 받을 수 있다(이슈 2 경계 10, spec-fixed 2장)는 규칙이 수령에서도 같은지 확인한다.
- 예외 2: 빠르게 두 번 누름(Play 조건)의 판단 부분을 엔티티에서 먼저 고정한다.
- 정상 4 · 5, 경계 5 · 6 · 7, 예외 3: 「만드는 것」의 `Save()`(ADR-8)와 시그니처의 실패하는 경우. 「껐다 켜도 남는다」, 「계정마다 따로」 Play 조건의 저장 부분을 EditMode로 먼저 고정한다.

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 출석 기록이 없는 계정, When 출석 창을 연다, Then 「보상 수령」 버튼을 누를 수 있다. Given 오늘 이미 받은 계정, When 출석 창을 연다, Then 버튼을 누를 수 없다.
- [ ] Given 출석 기록이 없는 계정으로 연 출석 창, When 「보상 수령」을 누른다, Then HUD의 젬이 10 늘고, 1일차가 체크로 바뀌며, 문구가 「오늘 보상을 받았어요. 내일 또 오세요!」로 바뀐다. 버튼은 누를 수 없게 되고 창은 열린 채 남는다.
- [ ] Given 2칸을 받은 계정에서 기기 날짜를 다음 날로 바꾼 상태, When 3일차를 수령한다, Then 골드가 1,000,000 는다. 4일차 보상(젬 50)이 나가지 않는다(수령 순서, ADR-4).
- [ ] Given 오늘 보상을 받은 상태, When 게임을 끄고 다시 켜서 같은 계정으로 로그인한다, Then 받은 칸이 체크로 남아 있고 「보상 수령」을 누를 수 없다.
- [ ] Given A 계정으로 오늘 보상을 받은 상태, When 게임을 다시 켜서 출석 기록이 없는 B 계정으로 로그인한다, Then B 계정은 1일차가 강조되고 받을 수 있다.
- [ ] Given 「보상 수령」 버튼, When 빠르게 두 번 누른다, Then 보상은 한 번만 들어온다.

이번 시나리오 단계에서 EditMode로 볼 수 없어 더한 조건이다(매니저의 새 바퀴 수령과 창이 이벤트로 일곱 칸을 다시 그리는지).

- [ ] Given PlayerPrefs에 그 계정의 칸 수 7과 어제 날짜를 넣은 상태, When 출석 창에서 「보상 수령」을 누른다, Then HUD의 젬이 10 늘고, 1일차만 체크이며 2~7일차의 체크는 꺼지고, 버튼은 누를 수 없게 된다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | |
| 시나리오 | OK | 정상 5 · 경계 7 · 예외 3, 이미 동작 0 |
| Red | OK | 새 테스트 15개 모두 실패(구현 없음 15), 기존 93개 통과 |
| Green | OK | 1번째 시도, 108개 통과 |
| 구현 | OK | `AttendanceManager.GetTodayReward`·`TryClaim`·`OnAttendanceChanged`, `ClaimAttendanceUseCase`, 팝업의 「보상 수령」 버튼과 다시 그리기. 먼저 연결할 것 1 |
| Play | OK | 연결 1(`_claimButton`), 통과 7 · 확인 못 함 0 |
| 검증 | OK | EditMode 조건 5개 모두 충족, ADR-4 수령 순서 확인 |
| Refactor | OK | 고친 것 1(팝업이 받을 수 있는지를 한 번만 묻게 함), 건너뛴 것 1(이슈 2의 `GetSlotState` 중복) |
| 커밋 | OK | 이 커밋 |

### Play 확인 결과

연결: GameScene `UI_AttendancePopup`의 `_claimButton` → `Window/ClaimButton`. 테스트 계정은 `tdd-loop-3a`~`3e@test.local`이다. 날짜를 바꾸는 조건은 기기 날짜 대신 PlayerPrefs의 마지막 수령 날짜를 어제로 넣어 확인했고, 「게임을 끄고 켠다」는 Play를 멈췄다가 다시 시작해서 확인했다.

- [x] 기록 없는 계정은 버튼을 누를 수 있고, 오늘 받은 계정은 누를 수 없다
- [x] 수령하면 젬 +10, 1일차 체크, 문구가 바뀌고, 버튼은 꺼지고 창은 열린 채 남는다
- [x] 2칸 + 어제 날짜에서 3일차를 받으면 골드 +1,000,000이고 젬은 그대로다
- [x] Play를 다시 시작해 같은 계정으로 로그인해도 체크가 남고 버튼은 꺼져 있다
- [x] A 계정으로 받은 뒤 B 계정으로 로그인하면 1일차가 강조되고 받을 수 있다
- [x] 두 번 빠르게 눌러도 보상은 한 번만 들어온다
- [x] 7칸 + 어제 날짜에서 받으면 젬 +10, 1일차만 체크다
