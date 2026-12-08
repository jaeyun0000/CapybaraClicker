# 이슈 1. 출석 창을 열고 7일 보상 보기

- 기준 문서: `issues.md` 이슈 1, `prd.md`
- 상태: 시그니처 승인(2026-12-08) / 시나리오 승인(2026-12-08) / Green(2026-12-08)

## 1. 시그니처

이슈 1의 「만드는 것」만 다룬다. 출석 상태, 체크·강조, 로그인 확인은 이슈 2, 수령은 이슈 3, 빨간 점과 자동 열기는 이슈 4에서 다룬다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs`
```csharp
// 출석 보상 한 줄(재화 종류와 금액)을 Inspector에서 넣는 기획 값.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type;
    [SerializeField] private double _amount;

    public CurrencyType Type => _type;
    public double Amount => _amount;
}
```
- 실패하는 경우: 없음(값을 그대로 돌려준다). 검사는 테이블의 `Validate`가 한다.

### `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs`
```csharp
// 1~7일차 출석 보상을 담고, 표가 규칙에 맞는지 검사하는 기획 값 테이블.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    public const int DayCount = 7;

    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards => _rewards;

    public void Validate();
    public Currency GetReward(int day);
}
```
- 실패하는 경우:
  - `Validate`: 문제가 하나라도 있으면 `InvalidOperationException`을 던진다. 메시지에는 에셋 이름과 **틀린 곳 전부**를 담는다.
    - 줄 수가 7이 아님 → 「7줄이어야 합니다(지금 N줄)」
    - 금액이 0보다 크지 않음(0, 음수, NaN) → 「N일차: 금액은 0보다 커야 합니다(지금 값: x)」
    - 정의되지 않은 재화 종류(`Count` 포함) → 「N일차: 정의되지 않은 재화 종류입니다(지금 값: x)」
    - 문제가 없으면 아무것도 하지 않는다.
  - `GetReward`: `day`가 1~`DayCount` 밖이면 `ArgumentOutOfRangeException`(「일차는 1~7이어야 합니다」). 범위 안이면 그 줄을 `Currency`로 돌려준다.
- 테스트가 값을 넣는 방법: `ScriptableObject.CreateInstance<AttendanceRewardTableSO>()` 뒤 `JsonUtility.FromJsonOverwrite("{\"_rewards\":[{\"_type\":1,\"_amount\":10}, …]}", table)`. 실제 기획 값은 `AssetDatabase.LoadAssetAtPath`로 `Assets/07_Data/AttendanceRewardTable.asset`을 읽는다.
- `DayCount`는 이슈 2의 `Attendance` 엔티티도 함께 쓴다.

### `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs`
```csharp
// 출석 보상 표를 들고 시작할 때 검사하며, 칸의 보상을 돌려주는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void OnAwake();
    public Currency GetReward(int day);
}
```
- 실패하는 경우:
  - `OnAwake`: 보상 표가 연결되지 않았으면 `InvalidOperationException`. 연결됐으면 `Validate()`를 부르고 그 예외를 그대로 올린다.
  - `GetReward`: 테이블의 `GetReward`와 같은 예외.
- EditMode 테스트 대상이 아니다(Unity 생명주기). Play로 확인한다.

### `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs`
```csharp
// 출석 창의 칸 하나에 일차, 보상 글, 재화 아이콘을 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;   // 칸의 Day
    [SerializeField] private Image _coinImage;           // 칸의 Coin

    public void SetReward(int day, Currency reward, Sprite icon);
}
```
- 보상 글은 `Day` 한 칸에 「N일차\n+금액 재화」로 쓴다. 프리팹의 `Day`는 Overflow가 Linked로 `Amount`에 이어져 있어 둘째 줄이 `Amount` 자리에 그려진다. `Amount`에는 따로 쓰지 않는다.
- `Check` · `Highlight`는 이슈 2에서 다룬다.

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`
```csharp
// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상을 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;   // Slot1~Slot7
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject[] _effects;        // FxGlow, FxRays, FxSparkle, Confetti
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    public void Open();
    public void Close();
}
```

### `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs`
```csharp
// HUD 출석 버튼을 누르면 출석 창을 여는 UI 클래스.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
}
```

## 2. 테스트 시나리오

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

테스트용 기본 표는 기획 값과 같다: 젬 10 · 젬 20 · 골드 1,000,000 · 젬 50 · 젬 100 · 젬 500 · 젬 1,000.

### 정상
- [x] [정상 1] AttendanceRewardTableSO.Validate — 7줄이고 금액이 모두 0보다 크며 재화 종류가 골드나 젬이면 예외가 나지 않는다
- [x] [정상 2] AttendanceRewardTableSO.GetReward — 기본 표에서 1일차를 물으면 젬 10을 돌려준다
- [x] [정상 3] AttendanceRewardTableSO.GetReward — 기본 표에서 3일차를 물으면 골드 1,000,000을 돌려준다
- [x] [정상 4] 기획 값 에셋 AttendanceRewardTable.asset — 검사하면 예외가 나지 않는다
- [x] [정상 5] 기획 값 에셋 AttendanceRewardTable.asset — 1 · 3 · 7일차를 물으면 젬 10 · 골드 1,000,000 · 젬 1,000이다(`[TestCase]` 세 경우)

### 경계
- [x] [경계 1] AttendanceRewardTableSO.GetReward — 기본 표에서 마지막 칸 7일차를 물으면 젬 1,000을 돌려준다
- [x] [경계 2] AttendanceRewardTableSO.Validate — 6줄이면 「7줄」을 담은 InvalidOperationException이 난다
- [x] [경계 3] AttendanceRewardTableSO.Validate — 8줄이면 「7줄」을 담은 InvalidOperationException이 난다
- [x] [경계 4] AttendanceRewardTableSO.Validate — 줄이 하나도 없으면 「7줄」을 담은 InvalidOperationException이 난다
- [x] [경계 5] AttendanceRewardTableSO.GetReward — 0일차를 물으면 ArgumentOutOfRangeException이 난다
- [x] [경계 6] AttendanceRewardTableSO.GetReward — 8일차를 물으면 ArgumentOutOfRangeException이 난다
- [x] [경계 7] AttendanceRewardTableSO.Validate — 2일차 재화 종류가 음수(-1)면 「2일차」와 「재화 종류」를 담은 InvalidOperationException이 난다
- [x] [경계 8] AttendanceRewardTableSO.Validate — 4일차 금액이 NaN이면 「4일차」와 「금액」을 담은 InvalidOperationException이 난다

### 예외
- [x] [예외 1] AttendanceRewardTableSO.Validate — 4일차 금액이 0이면 「4일차」를 담은 InvalidOperationException이 난다
- [x] [예외 2] AttendanceRewardTableSO.Validate — 3일차 금액이 음수(-5)면 「3일차」를 담은 InvalidOperationException이 난다
- [x] [예외 3] AttendanceRewardTableSO.Validate — 2일차 재화 종류가 정의되지 않은 값(5)이면 「2일차」를 담은 InvalidOperationException이 난다
- [x] [예외 4] AttendanceRewardTableSO.Validate — 2일차 재화 종류가 Count면 「2일차」를 담은 InvalidOperationException이 난다
- [x] [예외 5] AttendanceRewardTableSO.Validate — 6줄이면서 3일차 금액이 음수면 「7줄」과 「3일차」를 한 예외에 함께 담는다
- [x] [예외 6] AttendanceRewardTableSO.GetReward — 0일차를 물으면 「일차는 1~7이어야 합니다」를 담은 ArgumentOutOfRangeException이 난다
- [x] [예외 7] AttendanceRewardTableSO.GetReward — 8일차를 물으면 「일차는 1~7이어야 합니다」를 담은 ArgumentOutOfRangeException이 난다
- [x] [예외 8] AttendanceRewardTableSO.Validate — 2일차 금액이 0이면서 5일차 재화 종류가 Count면 「2일차」와 「5일차」를 한 예외에 함께 담는다
- [x] [예외 9] AttendanceRewardTableSO.Validate — 4일차 금액이 0이면 메시지에 「4일차」와 「금액」이 함께 담긴다

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 7줄이고 금액이 모두 0보다 크며 재화 종류가 골드나 젬인 보상 표, When 검사한다, Then 오류가 없다 | 정상 1, 정상 4 |
| Given 6줄인 보상 표, When 검사한다, Then 「7줄이 아니다」를 담은 예외가 난다 | 경계 2 |
| Given 4일차 금액이 0인 보상 표, When 검사한다, Then 4일차 금액이 잘못됐다는 예외가 난다 | 예외 1, 예외 9 |
| Given 2일차 재화 종류가 정의되지 않은 값인 보상 표, When 검사한다, Then 2일차 재화 종류가 잘못됐다는 예외가 난다 | 예외 3, 예외 4, 경계 7 |
| Given 6줄이면서 3일차 금액이 음수인 보상 표, When 검사한다, Then 두 문제가 한 번의 예외에 함께 담긴다 | 예외 5 |

완료 조건 밖에서 더한 시나리오와 이유:
- 정상 2 · 3, 경계 1 · 5 · 6: 시그니처의 `GetReward`와 1~7 범위 규칙을 확인한다. 화면이 칸마다 이 값을 그린다.
- 정상 4 · 5: 실제 기획 값 에셋이 규칙과 기획 표(PRD 1장)에 맞는지 확인한다. 에셋은 사람이 Editor에서 만든다.
- 경계 3 · 4: 7줄보다 많을 때와 빈 표도 「7줄」 규칙에 걸리는지 확인한다.
- 예외 2: 0뿐 아니라 음수도 막는지 확인한다.

ac-verifier 검증(2026-12-08)으로 더한 시나리오와 이유:
- 경계 7: 재화 종류 검사가 음수도 막는지 고정한다(완료 조건 「정의되지 않은 재화 종류」 ⚠️).
- 경계 8: 시그니처의 「NaN도 막는다」를 고정한다.
- 예외 6 · 7: 경계 5 · 6은 예외 타입만 봐서 `List` 인덱서의 예외로도 통과했다. 시그니처의 메시지까지 확인한다.
- 예외 8: 「틀린 곳 전부」가 여러 일차에서도 지켜지는지 확인한다.
- 예외 9: 「4일차」만이 아니라 무엇이 틀렸는지(금액)도 메시지에 있는지 확인한다(완료 조건 「4일차 금액이 잘못됐다」).

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [x] Given GameScene에 로그인해 들어온 상태, When HUD의 달력 아이콘을 누른다, Then 출석 창이 HUD 위에 열린다.
- [x] Given 열린 출석 창, When 칸을 본다, Then 1~7일차에 「젬 10」, 「젬 20」, 「골드 1,000,000」, 「젬 50」, 「젬 100」, 「젬 500」, 「젬 1,000」이 재화 아이콘과 함께 보인다. 프리팹의 임시 글자(「+100 골드」 등)는 보이지 않는다.
- [x] Given 열린 출석 창, When 창을 본다, Then 수령 연출(`FxGlow`, `FxRays`, `FxSparkle`, `Confetti`)이 꺼져 있다.
- [x] Given 열린 출석 창, When 닫기 버튼을 누른다, Then 창이 닫히고 다시 출석 버튼으로 열 수 있다.
- [x] Given 보상 표 에셋의 줄을 6줄로 줄인 상태, When Play를 누른다, Then Console에 보상 표 오류가 나온다.
