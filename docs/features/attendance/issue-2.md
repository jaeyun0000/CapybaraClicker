# 이슈 2. 내 출석 상태를 칸과 문구로 보기

- 기준 문서: `issues.md` 이슈 2, `prd.md`
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)

## 1. 시그니처

이슈 2의 「만드는 것」만 다룬다. 수령(`TryClaim`, `Save`, `GetTodayReward`, `ClaimAttendanceUseCase`, `OnAttendanceChanged`)은 이슈 3, 빨간 점·자동 열기·`OnApplicationFocus`는 이슈 4, 연출은 이슈 5에서 다룬다.

이슈 1에서 만든 것(지금 코드에 있음, 그대로 쓴다): `AttendanceReward`, `AttendanceRewardTableSO`(`DayCount`, `Validate()`, `GetReward(int day)`), `AttendanceManager`(`OnAwake`의 보상 표 확인·검사, `GetReward(int day)`), `UI_AttendanceSlot.SetReward`, `UI_AttendancePopup`(`Open`, `Close`, `OnEnable`에서 연출 끄기·보상 그리기), `UI_AttendanceButton`, `Assets/07_Data/AttendanceRewardTable.asset`.

### `Assets/01_Script/Outgame/Attendance/4.Domain/SlotState.cs`
```csharp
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
```
- 실패하는 경우: 없음.

### `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs`
```csharp
// 출석 기록을 읽기만 하는 약속. 기록을 바꾸는 일은 AttendanceManager만 한다.
public interface IReadOnlyAttendance
{
    // 이번 바퀴에서 받은 칸 수(0~7)
    int ClaimedCount { get; }

    // 마지막 수령 날짜(날짜만). 한 번도 안 받았으면 null
    DateTime? LastClaimDate { get; }

    // 오늘 받을 수 있는지
    bool CanClaim(DateTime today);

    // 오늘 받을 칸(1~7)
    int GetTodayDay();

    // 그 일차 칸의 상태
    SlotState GetSlotState(int day, DateTime today);
}
```
- 상태를 바꾸지 않는 판단 규칙(ADR-4)도 읽기 전용으로 내보낸다. `IReadOnlyUpgrade`가 계산한 값(`Cost`, `IsMaxLevel`)을 내보내는 것과 같다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs`
```csharp
// 받은 칸 수와 마지막 수령 날짜를 들고, 오늘 날짜를 받아 받을 수 있는지·오늘 칸·칸 상태를 계산하는 출석 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(int claimedCount, DateTime? lastClaimDate);

    public bool CanClaim(DateTime today);
    public int GetTodayDay();
    public SlotState GetSlotState(int day, DateTime today);
}
```
- 칸 수의 끝(7)은 이슈 1의 `AttendanceRewardTableSO.DayCount`를 쓴다.
- 규칙(spec-fixed 5장, ADR-4):
  - 생성자: `LastClaimDate`에는 `lastClaimDate?.Date`(날짜만)를 넣는다.
  - `CanClaim`: `LastClaimDate`가 null이거나 `today.Date`가 `LastClaimDate`와 다른 날이면 `true`. 앞선 날도 `true`(시계 조작은 막지 않는다). `today`의 시각은 보지 않는다.
  - `GetTodayDay`: `ClaimedCount`가 7이면 1, 아니면 `ClaimedCount + 1`.
  - `GetSlotState`:
    - 받을 수 있는 날: `ClaimedCount`가 7이면 1일차 Ready, 나머지 Wait. 아니면 `day <= ClaimedCount`는 Done, `day == ClaimedCount + 1`은 Ready, 나머지 Wait.
    - 받을 수 없는 날: `day <= ClaimedCount`는 Done, 나머지 Wait.
- 실패하는 경우:
  - 생성자: `claimedCount`가 0~7 밖이면 `ArgumentOutOfRangeException`(매개변수 `claimedCount`, 메시지 「받은 칸 수는 0~7이어야 합니다」, 실제 값 포함).
  - `GetSlotState`: `day`가 1~7 밖이면 `ArgumentOutOfRangeException`(매개변수 `day`, 메시지 「일차는 1~7이어야 합니다」). 이슈 1의 `GetReward`와 같은 문장이다.
  - `CanClaim`, `GetTodayDay`: 실패하지 않는다.
- 테스트가 값을 넣는 방법: 생성자로 바로 만든다. 예: `new Attendance(3, new DateTime(2026, 12, 10))`. 오늘 날짜는 메서드 인자로 넘긴다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/IDateProvider.cs`
```csharp
// 오늘 날짜를 알려 주는 약속. 기기 시계인지 서버인지는 구현이 정한다.
public interface IDateProvider
{
    // 오늘 날짜(시각 없이 날짜만)
    DateTime Today { get; }
}
```

### `Assets/01_Script/Outgame/Attendance/4.Domain/DeviceDateProvider.cs`
```csharp
// 기기 시계의 로컬 날짜를 오늘로 알려 주는 일반 클래스.
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today { get; }   // DateTime.Now.Date
}
```
- 실패하는 경우: 없음.
- EditMode 테스트 대상이 아니다. 기기 시계를 읽기만 하는 한 줄이고, 규칙 테스트는 날짜를 인자로 넘긴다(ADR-1).

### `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs`
```csharp
// 출석 기록을 읽는 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IAttendanceRepository
{
    // 저장된 출석 기록을 돌려준다. 값이 없거나 읽을 수 없으면 처음 상태(0칸, 날짜 없음)다.
    Attendance Load();
}
```
- ADR-8의 `void Save(IReadOnlyAttendance attendance)`는 저장을 만드는 이슈 3에서 이 약속에 더한다. 이번 이슈는 `Load()`만 만든다(뒤 이슈의 메서드를 미리 넣지 않는다).

### `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs`
```csharp
// 출석 기록을 계정(이메일)마다 PlayerPrefs에서 읽는 일반 클래스.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string ClaimedCountKey = "Attendance_ClaimedCount";
    private const string LastClaimDateKey = "Attendance_LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _email;

    public PlayerPrefsAttendanceRepository(string email);

    public Attendance Load();

    // 키를 만드는 유일한 곳. 예: capy@clicker.dev_Attendance_ClaimedCount
    private string GetKey(string name);
}
```
- 키(ADR-8): `{email}_Attendance_ClaimedCount`(int), `{email}_Attendance_LastClaimDate`(`yyyy-MM-dd`, InvariantCulture).
- 실패하는 경우:
  - 생성자: `email`이 null이거나 비었으면 `ArgumentException`(「이메일이 비어 있습니다.」). 재화·업그레이드 저장소와 같다.
  - `Load`:
    - 두 키가 모두 없으면 `new Attendance(0, null)`. 경고는 남기지 않는다.
    - 칸 수 키만 없으면 칸 수 0, 날짜 키만 없으면 날짜 null로 읽는다(ADR-8 단점에 적은 「한쪽 키만 없는 경우를 따로 막지 않는다」).
    - 칸 수 키가 있는데 정수로 읽히지 않거나(글자 `abc` 등) 0~7 밖이면, 또는 날짜 키가 있는데 `yyyy-MM-dd`로 읽히지 않으면 `Debug.LogWarning` **한 줄**(「출석 기록을 읽을 수 없어 처음 상태로 시작합니다」와 읽은 키·값)을 남기고 `new Attendance(0, null)`을 돌려준다. 예외는 던지지 않는다.
- 테스트가 값을 넣는 방법: 테스트 전용 이메일(`attendance-test@clicker.dev`)의 키에 `PlayerPrefs.SetInt` / `PlayerPrefs.SetString`으로 직접 넣는다. `SetUp`과 `TearDown`에서 그 두 키를 `PlayerPrefs.DeleteKey`로 지운다. 경고는 `LogAssert.Expect(LogType.Warning, …)`로 확인한다.

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` (이슈 1 코드에 더한다)
```csharp
// 출석 보상 표를 검사해 들고, 로그인한 계정의 출석 기록을 불러와 오늘 날짜로 판단한 결과를 돌려주는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private IAttendanceRepository _repository;
    private IDateProvider _dateProvider;
    private Attendance _attendance;

    // 오늘 받을 수 있는지. 오늘 날짜는 _dateProvider로 채운다.
    public bool CanClaim { get; }

    protected override void OnAwake();
    public IReadOnlyAttendance Get();
    public SlotState GetSlotState(int day);
    public Currency GetReward(int day);   // 이슈 1 그대로
}
```
- `OnAwake` 순서: 보상 표 확인·검사(이슈 1 그대로) → `_dateProvider = new DeviceDateProvider()` → `AccountManager.Instance?.Email`을 읽는다 → 로그인했으면 `_repository = new PlayerPrefsAttendanceRepository(email)`, `_attendance = _repository.Load()` → 로그인하지 않았으면 `_attendance = new Attendance(0, null)`로 두고 `Debug.LogWarning` 뒤 `SceneManager.LoadScene("LoginScene")`(`UpgradeManager`와 같은 모양).
- 실패하는 경우:
  - `OnAwake`: 이슈 1과 같다(보상 표 없음 → `InvalidOperationException`, `Validate()` 예외는 그대로 올린다). 로그인하지 않은 것은 예외가 아니라 LoginScene으로 돌려보낸다.
  - `GetSlotState`: 엔티티와 같은 `ArgumentOutOfRangeException`.
- EditMode 테스트 대상이 아니다(Unity 생명주기, 매니저 여러 개). Play로 확인한다.

### `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` (이슈 1 코드에 더한다)
```csharp
// 출석 창의 칸 하나에 일차, 보상 글, 재화 아이콘과 칸 상태(체크, 강조)를 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;       // 칸의 Check
    [SerializeField] private GameObject _highlight;   // 칸의 Highlight

    public void SetReward(int day, Currency reward, Sprite icon);   // 이슈 1 그대로
    public void SetState(SlotState state);
}
```
- `SetState`: Done이면 `Check`만, Ready이면 `Highlight`만 켜고, Wait이면 둘 다 끈다(ADR-7).

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (이슈 1 코드에 더한다)
```csharp
// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상과 칸 상태, 안내 문구를 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string CanClaimMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "오늘 보상을 받았어요. 내일 또 오세요!";

    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject[] _effects;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private TextMeshProUGUI _messageText;   // MessageText

    public void Open();
    public void Close();
}
```
- `OnEnable`: 이슈 1의 일에 더해, 칸마다 `AttendanceManager.Instance.GetSlotState(day)`로 `SetState`를 부르고, `AttendanceManager.Instance.CanClaim`으로 문구를 고른다(ADR-5 「창 열기」).
- 「보상 수령」 버튼(`ClaimButton`)은 건드리지 않는다(이슈 3).

### Unity 에디터 작업
- 칸 7개의 `UI_AttendanceSlot`에 `Check`, `Highlight`를 연결한다.
- `UI_AttendancePopup`에 `MessageText`를 연결한다.

## 2. 테스트 시나리오

테스트 파일:
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (엔티티 `Attendance`)
- `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` (저장소 `Load`)

날짜는 모두 2026년이다(12/10 = 2026-12-10).

### 정상
- [x] [정상 1] Attendance.CanClaim — 0칸, 날짜 없음, 오늘 12/10이면 true다
- [x] [정상 2] Attendance.GetTodayDay — 0칸, 날짜 없음이면 1이다
- [x] [정상 3] Attendance.GetSlotState — 0칸, 날짜 없음, 오늘 12/10이면 1일차는 Ready, 2~7일차는 Wait이다(Done 칸 0개)
- [x] [정상 4] Attendance.CanClaim — 3칸, 마지막 수령 12/10, 오늘 12/11이면 true다
- [x] [정상 5] Attendance.GetTodayDay — 3칸, 마지막 수령 12/10이면 4다
- [x] [정상 6] Attendance.GetSlotState — 3칸, 마지막 수령 12/10, 오늘 12/11이면 1~3일차는 Done, 4일차는 Ready, 5~7일차는 Wait이다
- [x] [정상 7] Attendance 생성자 — 칸 수 3, 날짜 12/10이면 ClaimedCount는 3, LastClaimDate는 12/10이다
- [x] [정상 8] PlayerPrefsAttendanceRepository.Load — 칸 수 키 3, 날짜 키 「2026-12-10」이 있으면 ClaimedCount 3, LastClaimDate 12/10인 기록을 돌려주고 경고가 없다

### 경계
- [x] [경계 1] Attendance.CanClaim — 3칸, 마지막 수령 12/10, 같은 날 12/10이면 false다
- [x] [경계 2] Attendance.GetSlotState — 3칸, 마지막 수령 12/10, 같은 날 12/10이면 1~3일차는 Done, 4~7일차는 Wait이다(Ready 칸 없음)
- [x] [경계 3] Attendance.CanClaim — 3칸, 마지막 수령 12/10, 며칠 지난 12/15이면 true다
- [x] [경계 4] Attendance.GetSlotState — 3칸, 마지막 수령 12/10, 며칠 지난 12/15이면 1~3일차는 Done, 4일차는 Ready다(1일차로 돌아가지 않는다)
- [x] [경계 5] Attendance.CanClaim — 7칸, 마지막 수령 12/10, 같은 날 12/10이면 false다
- [x] [경계 6] Attendance.GetSlotState — 7칸, 마지막 수령 12/10, 같은 날 12/10이면 1~7일차 모두 Done이다
- [x] [경계 7] Attendance.CanClaim — 7칸, 마지막 수령 12/10, 다음 날 12/11이면 true다
- [x] [경계 8] Attendance.GetTodayDay — 7칸, 마지막 수령 12/10이면 1이다
- [x] [경계 9] Attendance.GetSlotState — 7칸, 마지막 수령 12/10, 다음 날 12/11이면 1일차는 Ready, 2~7일차는 Wait이다
- [x] [경계 10] Attendance.CanClaim — 3칸, 마지막 수령 12/10, 앞선 날 12/5이면 true다(시계 조작은 막지 않는다)
- [x] [경계 11] Attendance 생성자 — 칸 수 7(끝), 날짜 12/10이면 예외 없이 ClaimedCount는 7이다
- [x] [경계 12] Attendance 생성자 — 날짜 12/10 23:59이면 LastClaimDate는 12/10 00:00(날짜만)이다
- [x] [경계 13] Attendance 생성자 — 날짜 null이면 LastClaimDate는 null이다
- [x] [경계 14] Attendance.CanClaim — 3칸, 마지막 수령 12/10, 오늘 12/10 23:59(시각 있음)이면 false다(날짜만 비교한다)
- [x] [경계 15] PlayerPrefsAttendanceRepository.Load — 두 키가 모두 없으면 ClaimedCount 0, LastClaimDate null인 기록을 돌려주고 경고가 없다
- [x] [경계 16] PlayerPrefsAttendanceRepository.Load — 칸 수 키 7(끝), 날짜 키 「2026-12-10」이면 ClaimedCount 7인 기록을 돌려주고 경고가 없다

### 예외
- [x] [예외 1] Attendance 생성자 — 칸 수 8이면 「받은 칸 수는 0~7이어야 합니다」를 담은 ArgumentOutOfRangeException이 난다
- [x] [예외 2] Attendance 생성자 — 칸 수 -1이면 「받은 칸 수는 0~7이어야 합니다」를 담은 ArgumentOutOfRangeException이 난다
- [x] [예외 3] Attendance.GetSlotState — 3칸, 마지막 수령 12/10, 오늘 12/11에 0일차를 물으면 「일차는 1~7이어야 합니다」를 담은 ArgumentOutOfRangeException이 난다
- [x] [예외 4] Attendance.GetSlotState — 3칸, 마지막 수령 12/10, 오늘 12/11에 8일차를 물으면 「일차는 1~7이어야 합니다」를 담은 ArgumentOutOfRangeException이 난다
- [x] [예외 5] PlayerPrefsAttendanceRepository 생성자 — 이메일이 null 또는 빈 문자열이면 ArgumentException이 난다(`[TestCase]` 두 경우)
- [x] [예외 6] PlayerPrefsAttendanceRepository.Load — 칸 수 키에 글자 「abc」가 들어 있으면 경고 로그 한 줄을 남기고 ClaimedCount 0, LastClaimDate null인 기록을 돌려준다
- [x] [예외 7] PlayerPrefsAttendanceRepository.Load — 칸 수 키가 8(범위 밖)이면 경고 로그 한 줄을 남기고 ClaimedCount 0, LastClaimDate null인 기록을 돌려준다
- [x] [예외 8] PlayerPrefsAttendanceRepository.Load — 칸 수 키가 -1(범위 밖)이면 경고 로그 한 줄을 남기고 ClaimedCount 0, LastClaimDate null인 기록을 돌려준다
- [x] [예외 9] PlayerPrefsAttendanceRepository.Load — 칸 수 키 3, 날짜 키 「abc」이면 경고 로그 한 줄을 남기고 ClaimedCount 0, LastClaimDate null인 기록을 돌려준다

### 추가 시나리오(Manager·UI·Load 경계)

2026-12-08, 사람 지시(「Manager랑 UI도 시나리오 추가해서 이어서 진행해 줘」)와 아래 「자율 루프 STOP」의 「더할 시나리오」로 더한다. 위 33개는 그대로 두고 번호를 이어 붙인다.

추가 테스트 파일:
- `Assets/01_Script/Tests/Editor/Attendance/UI_AttendanceSlotTests.cs` (칸 `UI_AttendanceSlot.SetState`)
- `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` (저장소 `Load`, 기존 파일에 더한다)

#### EditMode로 확인할 수 있는 것과 없는 것

| 대상 | EditMode | 근거 |
| --- | --- | --- |
| `UI_AttendanceSlot.SetState` | 한다 | 시그니처가 이미 있고 매니저·생명주기에 기대지 않는다. 칸 오브젝트를 만들어 상태별 `Check`·`Highlight` 켜짐을 바로 본다. |
| `PlayerPrefsAttendanceRepository.Load`의 한쪽 키·날짜 형식 | 한다 | 기존 저장소 테스트와 같은 방법(PlayerPrefs 키에 직접 넣기). |
| `AttendanceManager`(`OnAwake`의 로그인 확인·저장소·`Load`·`DeviceDateProvider`, `Get()`, `CanClaim`, `GetSlotState(int day)`) | 하지 않는다 | Unity 생명주기(`OnAwake`)와 `AccountManager`, `SceneManager`에 기댄다. 날짜·저장소를 넣는 초기화 메서드는 만들지 않는다: PRD ADR-1이 「테스트는 매니저를 거치지 않고 엔티티 메서드에 날짜를 바로 넘기므로, 테스트용 날짜 구현은 만들지 않는다」고 정했고, PRD 6장도 EditMode 대상을 엔티티 규칙과 보상 표 검사로 둔다. 매니저의 날짜 판단은 엔티티에 날짜를 채워 넘기기만 하므로 규칙과 범위 예외는 위 정상 1~6 · 경계 1~10 · 예외 3·4가 덮는다. 나머지는 「4. Play로 확인」에서 본다. |
| `UI_AttendancePopup`(`OnEnable`에서 칸 상태·문구 그리기, ADR-5) | 하지 않는다 | `AttendanceManager.Instance`가 있어야 그릴 수 있다. 문구를 고르는 순수 함수는 따로 빼지 않는다: CLAUDE.md 「함수는 재사용할 때만 나눈다」에 따라 이번 이슈에서 한 곳(`OnEnable`)에서만 쓰는 두 줄 분기를 테스트만을 위해 나누지 않는다. 「4. Play로 확인」에서 본다. |

#### 추가 시그니처 메모(새 시그니처 없음)
- `UI_AttendanceSlot.SetState(SlotState state)`(위 1장 그대로):
  - 실패하는 경우: 없음. Done / Ready / Wait 모두 `Check`와 `Highlight` 둘 다를 켜거나 끈다(미리 켜 둔 상태를 덮어쓴다, ADR-7).
  - 테스트가 값을 넣는 방법: `new GameObject`에 `AddComponent<UI_AttendanceSlot>()`를 붙이고, 자식 `Check`·`Highlight` 오브젝트를 만들어 `UnityEditor.SerializedObject`로 `_check`·`_highlight`에 연결한다(`FindProperty(...).objectReferenceValue`, `ApplyModifiedPropertiesWithoutUndo()`). 테스트만을 위한 public setter는 만들지 않는다(PRD ADR-2 Consequences의 `SerializedObject` 방법). 만든 오브젝트는 `TearDown`에서 `Object.DestroyImmediate`로 지운다. 켜짐은 `activeSelf`로 본다.
- `PlayerPrefsAttendanceRepository.Load`: 위 1장 그대로. 테스트 방법도 같다.

#### 정상
- [x] [정상 9] UI_AttendanceSlot.SetState — `Check`·`Highlight`가 모두 꺼진 칸에 Done을 넘기면 `Check`는 켜지고 `Highlight`는 꺼진다
- [x] [정상 10] UI_AttendanceSlot.SetState — `Check`·`Highlight`가 모두 꺼진 칸에 Ready를 넘기면 `Highlight`는 켜지고 `Check`는 꺼진다
- [x] [정상 11] UI_AttendanceSlot.SetState — `Check`·`Highlight`가 모두 켜진 칸에 Wait를 넘기면 둘 다 꺼진다

#### 경계
- [x] [경계 17] UI_AttendanceSlot.SetState — `Highlight`만 켜진 칸(프리팹 `Slot2`처럼)에 Done을 넘기면 `Check`는 켜지고 `Highlight`는 꺼진다(미리 켜 둔 상태를 덮어쓴다)
- [x] [경계 18] UI_AttendanceSlot.SetState — `Check`만 켜진 칸(프리팹 `Slot1`처럼)에 Ready를 넘기면 `Highlight`는 켜지고 `Check`는 꺼진다(미리 켜 둔 상태를 덮어쓴다)
- [x] [경계 19] PlayerPrefsAttendanceRepository.Load — 칸 수 키만 3이고 날짜 키가 없으면 ClaimedCount 3, LastClaimDate null인 기록을 돌려주고 경고가 없다 [이미 동작]
- [x] [경계 20] PlayerPrefsAttendanceRepository.Load — 날짜 키만 「2026-12-10」이고 칸 수 키가 없으면 ClaimedCount 0, LastClaimDate 12/10인 기록을 돌려주고 경고가 없다 [이미 동작]

#### 예외
- [x] [예외 10] PlayerPrefsAttendanceRepository.Load — 칸 수 키 3, 날짜 키 「2026/12/10」(형식이 다름)이면 경고 로그 한 줄을 남기고 ClaimedCount 0, LastClaimDate null인 기록을 돌려준다 [이미 동작]

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 처음 출석하는 상태(0칸, 날짜 없음), When 오늘(12/10) 날짜로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 1이며, Done 칸은 0개, 1일차는 Ready, 2~7일차는 Wait다 | 정상 1, 정상 2, 정상 3 |
| Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 같은 날(12/10)로 묻는다, Then 받을 수 없고, 1~3일차는 Done, 4~7일차는 Wait다(Ready 칸 없음) | 경계 1, 경계 2 |
| Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 다음 날(12/11)로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 4이며, 1~3일차는 Done, 4일차는 Ready다 | 정상 4, 정상 5, 정상 6 |
| Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 며칠 지난 날(12/15)로 묻는다, Then 받을 수 있고 오늘 받을 칸은 4다(빠진 날이 있어도 1일차로 돌아가지 않는다) | 경계 3, 경계 4, 정상 5 |
| Given 7칸을 받고 마지막 수령 날짜가 12/10인 상태, When 같은 날(12/10)로 묻는다, Then 받을 수 없고 일곱 칸 모두 Done이다 | 경계 5, 경계 6 |
| Given 7칸을 받고 마지막 수령 날짜가 12/10인 상태, When 다음 날(12/11)로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 1이며, 1일차는 Ready, 2~7일차는 Wait다 | 경계 7, 경계 8, 경계 9 |
| Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 그보다 앞선 날(12/5)로 묻는다, Then 받을 수 있다(시계 조작은 막지 않는다) | 경계 10 |
| Given 칸 수 8 또는 -1, When `Attendance`를 만든다, Then 예외가 난다 | 예외 1, 예외 2 |
| Given 시각이 들어 있는 날짜(12/10 23:59), When `Attendance`를 만든다, Then 마지막 수령 날짜는 날짜만 남는다(12/10) | 경계 12 |

완료 조건 밖에서 더한 시나리오와 이유:
- 정상 7, 경계 11 · 13: 생성자가 0~7 안의 값과 null 날짜를 그대로 받는지 확인한다.
- 경계 14: 「시각은 쓰지 않고 날짜만 비교한다」(spec-fixed 2장)를 `today` 쪽에서도 확인한다.
- 예외 3 · 4: 시그니처의 `GetSlotState` 일차 범위 예외.
- 정상 8, 경계 15 · 16, 예외 5~9: 시그니처의 저장소 `Load`와 생성자의 실패하는 경우(ADR-8). 깨진 값과 범위 밖 값에서 경고 한 줄과 기본값을 확인한다. Play 조건 「깨진 값」의 판단 부분을 EditMode로 먼저 고정한다.

추가 시나리오(Manager·UI·Load 경계) 대조. 이슈의 EditMode 완료 조건에는 없고, 「만드는 것」과 검증의 빠진 경계에서 나온 동작이다.

| 「만드는 것」·빠진 경계의 동작 | 시나리오 |
| --- | --- |
| `UI_AttendanceSlot`: Done이면 `Check`만 켠다(ADR-7) | 정상 9 |
| `UI_AttendanceSlot`: Ready이면 `Highlight`만 켠다(ADR-7) | 정상 10 |
| `UI_AttendanceSlot`: Wait이면 둘 다 끈다(ADR-7) | 정상 11 |
| `UI_AttendanceSlot`: 프리팹에 미리 켜 둔 `Check`·`Highlight`를 상태대로 덮어쓴다(ADR-7) | 경계 17, 경계 18 |
| `Load`: 칸 수 키만 있으면 날짜는 null로 읽는다(ADR-8) | 경계 19 |
| `Load`: 날짜 키만 있으면 칸 수는 0으로 읽는다(ADR-8) | 경계 20 |
| `Load`: 날짜가 `yyyy-MM-dd`가 아니면 경고 한 줄과 처음 상태다(ADR-8) | 예외 10 |

빠진 경계 「`AttendanceManager.GetSlotState(day)`의 범위 밖 day」는 EditMode 시나리오로 만들지 않는다. 매니저는 엔티티의 `GetSlotState`에 오늘 날짜를 채워 넘기기만 하고, 범위 예외는 예외 3 · 4가 엔티티에서 확인한다. 매니저를 EditMode로 띄우려면 테스트용 날짜 구현이 필요한데 PRD ADR-1이 만들지 않기로 정했다.

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 출석 기록이 없는 계정, When 출석 창을 연다, Then 1일차만 강조되고, 체크된 칸은 없으며, 문구는 「오늘 출석 보상을 받으세요.」다.
- [ ] Given PlayerPrefs에 그 계정의 칸 수 3과 오늘 날짜를 넣은 상태, When 출석 창을 연다, Then 1~3일차가 체크로 보이고, 강조된 칸이 없으며, 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- [ ] Given 그 계정의 칸 수 값을 글자(`abc`) 같은 깨진 값으로 넣은 상태, When GameScene에 들어온다, Then Console에 경고 로그가 한 줄 나오고, 창에는 처음 상태(1일차 강조)가 보인다.
- [ ] Given 로그인하지 않고 GameScene을 바로 Play한 상태, When 시작한다, Then LoginScene으로 돌아간다.

추가 시나리오(Manager·UI) 단계에서 EditMode로 볼 수 없어 더한 조건이다(매니저의 `Load`·`CanClaim`·`GetSlotState`와 창의 칸 상태·문구가 받을 수 있는 날에 Done과 Ready를 함께 그리는지).

- [ ] Given PlayerPrefs에 그 계정의 칸 수 3과 어제 날짜를 넣은 상태, When 출석 창을 연다, Then 1~3일차가 체크로 보이고, 4일차만 강조되며, 문구는 「오늘 출석 보상을 받으세요.」다.

## 자율 루프 STOP

- 일시: 2026-12-08
- 단계: 검증
- 재개: 2026-12-08, 사람 지시로 Manager·UI 시나리오를 더해 이어서 진행
- 이유: EditMode 완료 조건 9개는 모두 충족했다. 그러나 검증에서 빠진 경계가 나왔고(`missing_boundaries` 3개), 이슈 2의 「만드는 것」 중 Manager와 UI가 아직 stub(`NotImplementedException`)이거나 코드가 없다. 그래서 「Play로 확인」 조건 4개를 받쳐 줄 코드가 없다.
  - `AttendanceManager`: `Get()`, `CanClaim`, `GetSlotState(int day)`가 stub이다. `OnAwake`에서 로그인 확인(없으면 LoginScene으로), 저장소 생성과 `Load()`, `DeviceDateProvider` 생성을 하지 않는다.
  - `UI_AttendanceSlot.SetState`가 stub이다. `Check`, `Highlight` 필드가 없다.
  - `UI_AttendancePopup`에 칸 상태와 안내 문구(`MessageText`)를 그리는 코드가 없다.
- 남은 실패: 없음(EditMode 85개 통과)
- 다음에 사람이 할 일:
  1. Manager와 UI 구현을 시나리오와 테스트로 덮을지, 사이클 4단계(화면 연결)에서 바로 쓸지 정한다.
  2. 아래 시나리오를 더하고 Red → Green을 다시 돌린다.
  3. 작업 트리는 그대로 두었다(커밋하지 않음). 이어서 하거나 되돌린다.
- 빠진 경계(검증 결과):
  - `AttendanceManager.GetSlotState(day)`에 범위 밖 day가 오면 예외를 넘기는지 구현이 없어 확인할 수 없다.
  - `UI_AttendanceSlot.SetState`의 Done / Ready / Wait별 `Check`, `Highlight` 켜고 끄기가 구현되지 않았다.
  - `Load`에서 칸 수 키만 없거나 날짜 키만 없는 경우가 시나리오에 없다.
- 더할 시나리오:
  - [ ] [경계] PlayerPrefsAttendanceRepository.Load — 칸 수 키만 3이고 날짜 키가 없으면 ClaimedCount 3, LastClaimDate null이며 경고가 없다
  - [ ] [경계] PlayerPrefsAttendanceRepository.Load — 날짜 키만 「2026-12-10」이고 칸 수 키가 없으면 ClaimedCount 0, LastClaimDate 12/10이며 경고가 없다
  - [ ] [예외] PlayerPrefsAttendanceRepository.Load — 칸 수 키 3, 날짜 키 「2026/12/10」이면 경고 한 줄을 남기고 0칸, 날짜 null을 돌려준다

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | |
| 시나리오 | OK | 정상 8 · 경계 16 · 예외 9, 이미 동작 0 |
| Red | OK | 새 테스트 34개 모두 실패(구현 없음 34) |
| Green | OK | 1번째 시도, 85개 통과 |
| 검증 | STOP | EditMode 조건 9개 충족, 빠진 경계 3개, Play 조건 4개는 코드 없음 |
| Refactor | 하지 않음 | |
| 커밋 | 하지 않음 | |

### Play로 확인 (사람이 볼 것)

화면 연결(사이클 4단계)을 하지 않았다. Manager·UI 코드도 아직 없다.

- [ ] Given 출석 기록이 없는 계정, When 출석 창을 연다, Then 1일차만 강조되고, 체크된 칸은 없으며, 문구는 「오늘 출석 보상을 받으세요.」다. (코드 없음, 사람이 연결 필요)
- [ ] Given PlayerPrefs에 그 계정의 칸 수 3과 오늘 날짜를 넣은 상태, When 출석 창을 연다, Then 1~3일차가 체크로 보이고, 강조된 칸이 없으며, 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」다. (코드 없음, 사람이 연결 필요)
- [ ] Given 그 계정의 칸 수 값을 글자(`abc`) 같은 깨진 값으로 넣은 상태, When GameScene에 들어온다, Then Console에 경고 로그가 한 줄 나오고, 창에는 처음 상태(1일차 강조)가 보인다. (코드 없음, 사람이 연결 필요)
- [ ] Given 로그인하지 않고 GameScene을 바로 Play한 상태, When 시작한다, Then LoginScene으로 돌아간다. (코드 없음, 사람이 연결 필요)

## 자율 루프 결과

2026-12-08. 위 「자율 루프 STOP」 뒤, 사람 지시(「Manager랑 UI도 시나리오 추가해서 이어서 진행해 줘」)로 다시 돌린 결과다.

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | 재개(issue-2.md가 있어 0단계는 생략) |
| 시나리오 추가 | OK | 정상 3 · 경계 4 · 예외 1, 이미 동작 3. Manager와 Popup은 EditMode 대상에서 뺐다(PRD ADR-1, 「EditMode로 확인할 수 있는 것과 없는 것」 표) |
| Red | OK | 새 테스트 8개 중 5개 실패(구현 없음 5), 이미 동작 3개 통과, 기존 85개 통과 |
| Green | OK | 1번째 시도, 93개 통과. `AttendanceManager`와 `UI_AttendancePopup`은 테스트 없이 「만드는 것」대로 썼다 |
| 검증 | OK | EditMode 조건 9개 모두 충족, 빠진 경계 없음, Play 조건 5개 모두 코드 있음 |
| Refactor | OK | 고친 것 1(저장소 경고 문장을 상수로 뺌), 건너뛴 것 2 |
| 커밋 | OK | 아래 커밋 |

Refactor에서 건너뛴 것:
- `AttendanceManager.cs:34-37`: 이메일이 null인지만 보고 빈 문자열은 보지 않는다. 빈 문자열이면 저장소 생성자가 `ArgumentException`을 낸다. `CurrencyManager`, `UpgradeManager`도 같은 모양이라 그대로 두었다.
- `AttendanceManager`의 `_repository`와 `Get()`은 이슈 3(저장, 수령)에서 쓰므로 시그니처대로 두었다.

### Play로 확인 (사람이 볼 것)

화면 연결(사이클 4단계)을 하지 않았다. 먼저 Inspector에서 칸 7개의 `_check`·`_highlight`와 팝업의 `_messageText`를 연결한 뒤 Play에서 확인한다.

- [ ] Given 출석 기록이 없는 계정, When 출석 창을 연다, Then 1일차만 강조되고, 체크된 칸은 없으며, 문구는 「오늘 출석 보상을 받으세요.」다. (사람이 연결 필요)
- [ ] Given PlayerPrefs에 그 계정의 칸 수 3과 오늘 날짜를 넣은 상태, When 출석 창을 연다, Then 1~3일차가 체크로 보이고, 강조된 칸이 없으며, 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」다. (사람이 연결 필요)
- [ ] Given 그 계정의 칸 수 값을 글자(`abc`) 같은 깨진 값으로 넣은 상태, When GameScene에 들어온다, Then Console에 경고 로그가 한 줄 나오고, 창에는 처음 상태(1일차 강조)가 보인다. (사람이 연결 필요)
- [ ] Given 로그인하지 않고 GameScene을 바로 Play한 상태, When 시작한다, Then LoginScene으로 돌아간다. (`AccountManager.Email`이 로그아웃 상태에서 null인지도 함께 본다)
- [ ] Given PlayerPrefs에 그 계정의 칸 수 3과 어제 날짜를 넣은 상태, When 출석 창을 연다, Then 1~3일차가 체크로 보이고, 4일차만 강조되며, 문구는 「오늘 출석 보상을 받으세요.」다. (사람이 연결 필요)

### Play 확인 결과 (2026-12-08, 4단계 자동 실행)

연결: GameScene의 `UI_AttendancePopup` 칸 7개의 `_check`·`_highlight`, 팝업의 `_messageText`. 컴포넌트가 프리팹 에셋이 아니라 씬의 프리팹 인스턴스에 붙어 있어서 씬에 연결했다. 테스트 계정은 `tdd-loop-2@test.local`이다.

- [x] 출석 기록이 없는 계정 → 1일차만 강조, 체크 없음, 「오늘 출석 보상을 받으세요.」
- [x] 칸 수 3 + 오늘 날짜 → 1~3일차 체크, 강조 없음, 「오늘 보상을 받았어요. 내일 또 오세요!」
- [x] 칸 수 `abc` → 경고 한 줄, 1일차 강조
- [x] 로그인 없이 GameScene Play → LoginScene으로 감(`AccountManager.Email`은 null)
- [x] 칸 수 3 + 어제 날짜 → 1~3일차 체크, 4일차만 강조, 「오늘 출석 보상을 받으세요.」
