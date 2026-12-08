# 이슈 1. 손으로 누르면 피버 게이지가 찬다

- 기준 문서: `issues.md` 이슈 1, `prd.md`
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)

## 1. 시그니처

이슈 1의 「만드는 것」만 다룬다. 피버 시작(`AddClick`이 피버까지 클릭 수에 닿을 때), `RemainingTime`, 피버 중 `GaugeRatio`, `FeverManager.DamageMultiplier`, `Capybara.Hit`의 배율 곱하기, 피버 중 그리기는 이슈 2에서, `Tick`과 `FeverManager.Update`는 이슈 3에서 다룬다.

앞 이슈가 없으므로 피버 코드는 모두 새로 만든다. 지금 코드에서 그대로 쓰는 것: `SingletonBehaviour<T>`, `ClickInfo`, `ClickType`, `Capybara.Hit`, `Clicker`(UI 위 누름을 이미 걸러 냄), `AutoClicker`(`ClickType.Auto`로 친다).

파일 자리는 PRD ADR-7 표를 그대로 따른다. `2.UseCase`, `5.Repository`는 만들지 않는다(ADR-1).

### `Assets/01_Script/Outgame/Fever/4.Domain/FeverSpecSO.cs`
```csharp
// 피버까지 클릭 수, 피버 시간, 대미지 배율을 담고, 값이 규칙에 맞는지 검사하는 피버 기획 값.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private int _clicksToFever;
    [SerializeField] private float _duration;
    [SerializeField] private double _damageMultiplier;

    // 게이지를 가득 채우는 손 클릭 수(기획 값 30)
    public int ClicksToFever => _clicksToFever;

    // 피버가 이어지는 시간(초, 기획 값 10)
    public float Duration => _duration;

    // 피버 중 대미지에 곱하는 값(기획 값 2)
    public double DamageMultiplier => _damageMultiplier;

    public void Validate();
}
```
- 실패하는 경우:
  - `Validate`: 문제가 하나라도 있으면 `InvalidOperationException`을 던진다. 메시지에는 에셋 이름과 **틀린 곳 전부**를 담는다(ADR-6, `AttendanceRewardTableSO.Validate`와 같은 모양).
    - 클릭 수가 1 미만(0, 음수) → 「피버까지 클릭 수는 1 이상이어야 합니다(지금 값: x)」
    - 시간이 0보다 크지 않음(0, 음수, NaN) → 「피버 시간은 0보다 커야 합니다(지금 값: x)」
    - 배율이 1 이상이 아님(1 미만, NaN) → 「대미지 배율은 1 이상이어야 합니다(지금 값: x)」
    - 첫 줄은 「피버 기획 값 '{에셋 이름}'이 잘못됐습니다.」
    - 문제가 없으면 아무것도 하지 않는다.
  - 세 문구의 열쇠말 「클릭 수」, 「시간」, 「배율」은 서로 겹치지 않는다. 테스트는 이 열쇠말로 어느 칸이 틀렸는지 본다.
- 필드에 기본값을 두지 않는다(새로 만든 에셋은 0 · 0 · 0이라 검사에 걸린다). 실제 값은 `FeverSpec.asset`에 넣는다.
- 테스트가 값을 넣는 방법: `ScriptableObject.CreateInstance<FeverSpecSO>()` 뒤 `JsonUtility.FromJsonOverwrite("{\"_clicksToFever\":30,\"_duration\":10,\"_damageMultiplier\":2}", spec)`. 숫자는 `CultureInfo.InvariantCulture`로 적는다(NaN은 `AttendanceRewardTableTests`처럼 「NaN」 그대로 넣는다). 테스트만을 위한 public setter는 만들지 않는다. 실제 기획 값은 `AssetDatabase.LoadAssetAtPath<FeverSpecSO>("Assets/07_Data/FeverSpec.asset")`로 읽는다. 만든 인스턴스는 `TearDown`에서 `Object.DestroyImmediate`로 지운다.
- PRD ADR-6 Consequences는 `SerializedObject`를 적었지만, 출석 보상 표 테스트와 같은 `JsonUtility.FromJsonOverwrite`를 쓴다. 둘 다 private 직렬화 필드에 값을 넣는 방법이라 ADR의 결정(검사를 에셋에 두고 EditMode로 확인)과 어긋나지 않는다.

### `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs`
```csharp
// 피버 상태를 읽기만 하는 약속. 상태를 바꾸는 일은 FeverManager만 한다.
public interface IReadOnlyFever
{
    // 피버가 아닐 때 모은 손 클릭 수(0~피버까지 클릭 수)
    int ClickCount { get; }

    // 지금 피버 중인지
    bool IsFever { get; }

    // 게이지가 찬 정도(0~1)
    float GaugeRatio { get; }

    // 지금 대미지에 곱할 값. 피버가 아니면 1
    double DamageMultiplier { get; }
}
```
- `RemainingTime`은 이슈 2에서 더한다.

### `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs`
```csharp
// 피버 기획 값을 들고, 모은 손 클릭 수와 피버 여부로 게이지 비율과 대미지 배율을 계산하는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpecSO _spec;

    public int ClickCount { get; private set; }
    public bool IsFever { get; private set; }

    // 피버가 아니면 모은 클릭 수 ÷ 피버까지 클릭 수
    public float GaugeRatio { get; }

    // 피버 중이면 기획 값의 배율, 아니면 1
    public double DamageMultiplier { get; }

    public Fever(FeverSpecSO spec);

    public bool AddClick();
}
```
- 실패하는 경우:
  - 생성자: `spec`이 `null`이면 `ArgumentNullException`(매개변수 이름 `spec`, 「피버 기획 값이 없습니다.」). `Upgrade`가 `UpgradeSpec`을 받는 모양(ADR-3).
  - 생성자는 기획 값을 검사하지 않는다. 검사는 `FeverSpecSO.Validate()`가 하고, `FeverManager`가 `Fever`를 만들기 전에 부른다(ADR-6 Alternatives: 생성자에서 검사하지 않는다).
  - `AddClick`: 이슈 1에서는 실패하는 경우가 없다. `ClickCount`를 1 올리고 `true`를 돌려준다. 피버 중이면 `false`, 피버까지 클릭 수에 닿으면 피버 시작은 이슈 2에서 더한다(ADR-4).
- `IsFever`는 이슈 1에서 늘 `false`다. `DamageMultiplier`는 이슈 1에서 늘 1이다(피버가 아니면 1, 기획 값의 배율을 읽지 않는다).
- `GaugeRatio`는 `float` 나눗셈이다. 테스트는 `Is.EqualTo(1f / 30f).Within(1e-6f)`처럼 오차를 두고 본다.
- 테스트가 값을 넣는 방법: 위 `FeverSpecSO`처럼 만든 기획 값을 생성자에 넘긴다. 클릭은 `AddClick()`을 N번 부른다.

### `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs`
```csharp
// 피버 기획 값을 검사해 피버 상태를 들고, 손 클릭을 모으면 알리는 싱글톤 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    private Fever _fever;

    // 손 클릭이 모였을 때 낸다(이슈 3부터 피버 중 매 프레임에도 낸다).
    public event Action<IReadOnlyFever> OnFeverChanged;

    protected override void OnAwake();

    public IReadOnlyFever Get();

    public void AddClick();
}
```
- 실패하는 경우:
  - `OnAwake`: 기획 값 에셋이 연결되지 않았으면 `InvalidOperationException`(「피버 기획 값이 연결되지 않았습니다.」). 연결됐으면 `Validate()`를 부르고 그 예외를 그대로 올린다. 통과하면 `new Fever(_spec)`. `AttendanceManager.OnAwake`와 같은 모양.
  - `Get`: 없음. 피버 상태를 읽기 전용으로 돌려준다.
  - `AddClick`: 엔티티의 `AddClick()`이 `true`면 `OnFeverChanged`를 내고, `false`면 아무것도 내지 않는다.
- `AddClick`의 반환을 `void`로 정했다. 부르는 곳은 `Capybara.Hit` 하나이고 결과를 쓰지 않는다. 성공·실패는 엔티티의 `bool`로 EditMode에서 확인한다. ADR-4는 매니저 `AddClick`의 반환 타입을 정하지 않았으므로 ADR과 어긋나지 않는다.
- 저장소가 없으므로 저장하지 않는다(ADR-1, spec-fixed 4장). 계정도 보지 않는다.
- `DamageMultiplier`는 이슈 2에서, `Update`는 이슈 3에서 더한다.
- EditMode 테스트 대상이 아니다(Unity 생명주기 `OnAwake`, 직렬화 필드 연결). 규칙은 엔티티와 기획 값 테스트가 덮고, 매니저는 「4. Play로 확인」에서 본다.

### `Assets/01_Script/Ingame/Capybara/Capybara.cs` (고침)
```csharp
// 클릭으로 맞는 카피바라. 맞으면 대미지만큼 골드를 올리고, 붙어 있는 연출을 모두 재생하며, 손 클릭이면 피버 게이지에 모은다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    public void Hit(ClickInfo clickInfo);
}
```
- 시그니처는 바뀌지 않는다. 본문 순서(ADR-2의 1·4·5단계):
  1. 대미지가 0 이하면 아무것도 하지 않는다(지금 그대로).
  2. 골드를 더하고 연출을 재생한다(지금 그대로).
  3. `clickInfo.ClickType == ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다.
- ADR-2의 2·3단계(배율 읽기, 곱한 새 `ClickInfo`)는 이슈 2에서 더한다.
- 실패하는 경우: `FeverManager`가 씬에 없으면 `NullReferenceException`이다. `CurrencyManager.Instance.Add`와 같이 null을 따로 막지 않는다(매니저는 GameScene에 항상 있다).
- `Clicker`, `AutoClicker`는 고치지 않는다(ADR-2). UI 위 누름은 `Clicker`가 이미 걸러 `Hit`까지 오지 않는다.
- EditMode 테스트 대상이 아니다(MonoBehaviour와 `CurrencyManager`·`FeverManager`·`FeedbackContainer` 싱글톤을 엮는다, PRD 6장). Play로 확인한다.

### `Assets/01_Script/UI/Fever/UI_FeverGauge.cs`
```csharp
// 피버 상태가 바뀌면 게이지 채움, 그림, 글자, 배너를 다시 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;                  // Gauge > Fill
    [SerializeField] private TextMeshProUGUI _percentText; // Gauge > Percent
    [SerializeField] private GameObject _banner;           // Banner
    [SerializeField] private Sprite _normalFillSprite;     // Main_FeverGaugeFill
    [SerializeField] private Sprite _feverFillSprite;      // FeverGaugeFill_Fever

    private void Start();
    private void OnDestroy();
    private void Draw(IReadOnlyFever fever);
}
```
- `Start`: `FeverManager.Instance.OnFeverChanged += Draw` 구독 뒤 `Draw(FeverManager.Instance.Get())`로 한 번 그린다(ADR-8, 프리팹 저장 상태에 기대지 않는다).
- `OnDestroy`: `FeverManager.Instance`가 있으면 구독을 해제한다(씬을 닫을 때 매니저가 먼저 사라질 수 있다).
- `Draw`(이슈 1, 피버가 아닐 때): `_fill.fillAmount = GaugeRatio`, `_fill.sprite = _normalFillSprite`, 글자는 `Mathf.FloorToInt(GaugeRatio * 100f)` + 「%」, `_banner.SetActive(false)`. 피버 중 분기(`_feverFillSprite`, 「MAX!」, 배너 켬)는 이슈 2에서 더한다. `_feverFillSprite`는 「Unity 에디터 작업」대로 이슈 1에서 연결만 해 둔다.
- `Draw`는 `Start`와 이벤트 두 곳에서 쓰므로 나눈다(CLAUDE.md 「재사용할 때만 나눈다」). 테스트만을 위해 public으로 열지 않는다.
- 실패하는 경우: 없음. 연결이 빠지면 `NullReferenceException`이다(다른 UI와 같다).
- EditMode 테스트 대상이 아니다. `FeverManager.Instance`가 있어야 그리고, 그리는 함수가 private이다. 「4. Play로 확인」에서 0% · 3% · 50% · 96%와 배너 꺼짐을 본다.

### `Assets/07_Data/FeverSpec.asset`
- `FeverSpecSO` 에셋. 피버까지 클릭 수 30, 피버 시간 10, 대미지 배율 2. Unity 에디터에서 만든다.

### Unity 에디터 작업
- GameScene의 `--- Manager ---` 아래에 `FeverManager` 오브젝트를 두고 `_spec`에 `FeverSpec.asset`을 연결한다.
- `UI_FeverGauge` 프리팹 루트에 `UI_FeverGauge` 컴포넌트를 붙이고 `Fill`, `Percent`, `Banner`, `Main_FeverGaugeFill`, `FeverGaugeFill_Fever`를 연결한다(ADR-8).

## 2. 테스트 시나리오

테스트 파일(PRD ADR-7):
- `Assets/01_Script/Tests/Editor/Fever/FeverSpecTests.cs` (기획 값 `FeverSpecSO`)
- `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (엔티티 `Fever`)

따로 적지 않으면 기획 값은 「클릭 수 30, 시간 10, 배율 2」다. 기획 값 테스트의 에셋 이름은 `TestFeverSpec`으로 둔다.

### 정상
- [x] [정상 1] FeverSpecSO.Validate — 클릭 수 30, 시간 10, 배율 2이면 예외가 나지 않는다
- [x] [정상 2] 기획 값 에셋 FeverSpec.asset — 검사하면 예외가 나지 않는다
- [x] [정상 3] 기획 값 에셋 FeverSpec.asset — 클릭 수 30, 시간 10, 배율 2다
- [x] [정상 4] Fever 생성자 — 새로 만들면 ClickCount 0, GaugeRatio 0, IsFever false, DamageMultiplier 1이다
- [x] [정상 5] Fever.AddClick — 새 Fever에서 1번 모으면 true를 돌려주고, ClickCount 1, GaugeRatio 1/30이다
- [x] [정상 6] Fever.AddClick — 새 Fever에서 15번 모으면 ClickCount 15, GaugeRatio 0.5다
- [x] [정상 7] Fever.GaugeRatio — 클릭 수 10인 기획 값으로 만든 Fever에서 5번 모으면 0.5다(30을 코드에 박지 않는다)

### 경계
- [x] [경계 1] FeverSpecSO.Validate — 클릭 수 1(최소), 시간 10, 배율 2이면 예외가 나지 않는다
- [x] [경계 2] FeverSpecSO.Validate — 클릭 수 30, 시간 10, 배율 1(최소)이면 예외가 나지 않는다
- [x] [경계 3] FeverSpecSO.Validate — 클릭 수 0이면 「클릭 수」를 담은 InvalidOperationException이 난다
- [x] [경계 4] FeverSpecSO.Validate — 시간 0이면 「시간」을 담은 InvalidOperationException이 난다
- [x] [경계 5] FeverSpecSO.Validate — 시간 NaN이면 「시간」을 담은 InvalidOperationException이 난다
- [x] [경계 6] FeverSpecSO.Validate — 배율 NaN이면 「배율」을 담은 InvalidOperationException이 난다
- [x] [경계 7] Fever.AddClick — 새 Fever에서 29번 모으면 29번 모두 true이고, ClickCount 29, GaugeRatio 29/30, IsFever false, DamageMultiplier 1이다
- [x] [경계 8] Fever.DamageMultiplier — 배율 3인 기획 값으로 만든 Fever에서 피버가 아니면(5번 모음) 1이다(기획 값의 배율을 쓰지 않는다)

### 예외
- [x] [예외 1] FeverSpecSO.Validate — 클릭 수 -1이면 「클릭 수」를 담은 InvalidOperationException이 난다
- [x] [예외 2] FeverSpecSO.Validate — 시간 -1이면 「시간」을 담은 InvalidOperationException이 난다
- [x] [예외 3] FeverSpecSO.Validate — 배율 0.5이면 「배율」을 담은 InvalidOperationException이 난다
- [x] [예외 4] FeverSpecSO.Validate — 클릭 수 0이면서 시간 -1이면 「클릭 수」와 「시간」을 한 예외에 함께 담는다
- [x] [예외 5] FeverSpecSO.Validate — 클릭 수 0, 시간 0, 배율 0이면 「클릭 수」, 「시간」, 「배율」을 한 예외에 모두 담는다
- [x] [예외 6] FeverSpecSO.Validate — 이름이 `TestFeverSpec`인 에셋의 클릭 수가 0이면 메시지에 「TestFeverSpec」이 담긴다
- [x] [예외 7] Fever 생성자 — 기획 값이 null이면 ArgumentNullException이 난다

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 클릭 수 30, 시간 10, 배율 2인 기획 값, When 검사한다, Then 오류가 없다 | 정상 1, 정상 2 |
| Given 클릭 수가 0인 기획 값, When 검사한다, Then 클릭 수가 잘못됐다는 예외가 난다 | 경계 3 |
| Given 시간이 0인 기획 값, When 검사한다, Then 시간이 잘못됐다는 예외가 난다 | 경계 4 |
| Given 배율이 0.5인 기획 값, When 검사한다, Then 배율이 잘못됐다는 예외가 난다 | 예외 3 |
| Given 클릭 수 0이면서 시간 -1인 기획 값, When 검사한다, Then 두 문제가 한 번의 예외에 함께 담긴다 | 예외 4 |
| Given 기획 값 없이(`null`), When `Fever`를 만든다, Then 예외가 난다 | 예외 7 |
| Given 새로 만든 `Fever`, When 상태를 읽는다, Then 모은 클릭 수 0, 게이지 비율 0, 피버 아님, 대미지 배율 1이다 | 정상 4 |
| Given 새로 만든 `Fever`, When 손 클릭을 1번 모은다, Then 모은 클릭 수 1, 게이지 비율 1/30이고 모으기가 성공(`true`)이다 | 정상 5 |
| Given 새로 만든 `Fever`, When 손 클릭을 29번 모은다, Then 모은 클릭 수 29, 게이지 비율 29/30이고 피버가 아니며 대미지 배율은 1이다 | 경계 7 |

완료 조건 밖에서 더한 시나리오와 이유:
- 정상 2 · 3: 실제 기획 값 에셋이 규칙과 기획 값(spec-fixed 3장, 30 · 10 · 2)에 맞는지 확인한다. 에셋은 Unity 에디터에서 만든다.
- 정상 6: Play 조건 「15번 → 50%」의 비율 부분을 엔티티에서 먼저 고정한다.
- 정상 7, 경계 8: 피버까지 클릭 수와 배율을 코드에 박지 않고 기획 값에서 읽는지(또는 피버가 아니면 읽지 않는지) 확인한다.
- 경계 1 · 2: 검사의 최솟값(클릭 수 1, 배율 1)이 통과하는지 확인한다(spec-fixed 3장 「1 이상」).
- 경계 5 · 6: 시그니처의 「NaN도 막는다」(ADR-6)를 고정한다.
- 예외 1 · 2: 0뿐 아니라 음수도 막는지 확인한다.
- 예외 5 · 6: 「틀린 곳 전부」와 「에셋 이름」을 담는 메시지 시그니처를 확인한다.

#### EditMode로 확인할 수 있는 것과 없는 것

| 대상 | EditMode | 근거 |
| --- | --- | --- |
| `FeverSpecSO.Validate`, 기획 값 에셋 | 한다 | `ScriptableObject.CreateInstance`와 `JsonUtility.FromJsonOverwrite`로 만든다(PRD 6장). |
| `Fever`(생성자, `AddClick`, `GaugeRatio`, `DamageMultiplier`) | 한다 | 매니저·생명주기에 기대지 않는 일반 클래스다(ADR-3, ADR-4). |
| `FeverManager`(`OnAwake`의 에셋 확인·검사, `Get`, `AddClick`의 이벤트) | 하지 않는다 | `SingletonBehaviour`의 `Awake`→`OnAwake` 생명주기와 직렬화 필드 연결에 기댄다. PRD 6장이 EditMode 대상을 엔티티 규칙과 기획 값 검사로 둔다. 검사 규칙은 `Validate` 시나리오가, 모으기 규칙은 `Fever` 시나리오가 덮는다. 에셋 미연결·검사 실패의 오류는 「4. Play로 확인」에서 본다. |
| `Capybara.Hit`의 손 클릭 모으기(오리 공격은 모으지 않음) | 하지 않는다 | MonoBehaviour와 `CurrencyManager`·`FeverManager`·`FeedbackContainer`를 엮는 순서다(PRD 「정의서와 다른 곳」, ADR-2 Consequences, 6장). 「4. Play로 확인」의 오리 공격 조건으로 본다. |
| `UI_FeverGauge`(`Start` 구독·첫 그리기, `Draw`) | 하지 않는다 | `FeverManager.Instance`가 있어야 그리고, `Draw`는 private이다. 테스트만을 위해 열지 않는다(CLAUDE.md, ADR-8). 화면(ADR-8)은 PRD 6장대로 Play로 확인한다. |

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 로그인해 GameScene에 들어온 상태, When 화면을 본다, Then 피버 게이지가 비어 있고 글자는 「0%」, 배너는 꺼져 있다.
- [ ] Given 빈 게이지, When 카피바라를 손으로 1번 누른다, Then 게이지가 조금 차고 글자가 「3%」가 된다.
- [ ] Given 빈 게이지, When 카피바라를 손으로 15번 누른다, Then 게이지가 절반 차고 글자가 「50%」가 된다.
- [ ] Given 게이지가 「50%」인 상태, When 누르지 않고 5초 기다린다(오리가 그동안 공격한다), Then 게이지와 글자가 그대로다.
- [ ] Given 게이지가 「50%」인 상태, When 업그레이드 버튼 같은 UI 위를 누른다, Then 게이지가 오르지 않는다.
- [ ] Given `FeverSpec.asset`의 클릭 수를 0으로 바꾼 상태, When Play를 누른다, Then Console에 피버 기획 값 오류가 나온다(확인 뒤 30으로 되돌린다).

시나리오 단계에서 EditMode로 볼 수 없어 더한 조건이다(매니저의 에셋 미연결 오류, 「N%」 버림이 29번에서도 맞는지).

- [ ] Given GameScene의 `FeverManager`에서 기획 값 연결을 비운 상태, When Play를 누른다, Then Console에 피버 기획 값이 연결되지 않았다는 오류가 나온다(확인 뒤 `FeverSpec.asset`을 다시 연결한다).
- [ ] Given 빈 게이지, When 카피바라를 손으로 29번 누른다, Then 글자가 「96%」이고 배너는 꺼져 있다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 9 · Play 6 |
| 시나리오 | OK | 정상 7 · 경계 8 · 예외 7, 이미 동작 0 |
| Red | OK | 새 테스트 22개. 처음에는 `FeverSpec.asset`이 없어 2개가 「그 밖」으로 실패했다. 「만드는 것」에 값(30·10·2)까지 정해진 에셋이라 만들고 다시 나누니 21개가 구현이 없어서 실패했고, 정상 3(에셋 값 확인)은 에셋을 만들면서 통과했다 |
| Green | OK | 1번째 시도, 130개 통과 |
| 구현 | OK | `FeverManager`, `Capybara.Hit`의 손 클릭 모으기, `UI_FeverGauge`. 먼저 연결할 것 2 |
| Play | OK | 연결 2(`FeverManager`와 `_spec`, 프리팹의 `UI_FeverGauge`), 통과 8 |
| 검증 | OK | EditMode 조건 9개 모두 충족, ADR-2 순서 맞음 |
| Refactor | OK | 고친 것 0 |
| 커밋 | OK | 이 커밋 |

### Play 확인 결과

캡처는 `docs/features/fever/play/issue-1-{번호}.png`이다. 카피바라 클릭은 `InputSystem.QueueStateEvent`로 Mouse에 누름과 뗌을 넣어 실제 입력 경로로 확인했다.

- [x] 1. 처음에 0%이고 배너는 꺼져 있다
- [x] 2. 1번 누르면 3%
- [x] 3. 15번 누르면 50%
- [x] 4. 5초 기다려도(오리 공격) 50% 그대로
- [x] 5. 업그레이드 버튼을 눌러도 그대로
- [x] 6. 클릭 수가 0이면 기획 값 오류(확인 뒤 30으로 되돌림)
- [x] 7. 기획 값 연결을 비우면 「연결되지 않았습니다」 오류(확인 뒤 다시 연결함)
- [x] 8. 29번 누르면 96%, 배너는 꺼져 있다

참고: 6·7에서 매니저 오류 뒤에 `UI_FeverGauge.Draw`의 NullReferenceException이 하나 더 따라 나온다. 검증 단계는 첫 오류가 원인을 알리므로 문제가 아니라고 판단했다(개발 중 설정 오류).
