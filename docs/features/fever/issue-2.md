# 이슈 2. 30번이면 피버 시작, 대미지 두 배

- 기준 문서: `issues.md` 이슈 2, `prd.md`
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)

## 1. 시그니처

이슈 2의 「만드는 것」만 다룬다. `Fever.Tick`과 `FeverManager.Update`(피버가 끝나는 것)는 이슈 3에서 다룬다. 이 이슈까지만 끝낸 상태에서는 피버가 끝나지 않는다.

### 앞 이슈(이슈 1)에서 이미 있는 것

지금 코드에서 확인했다. 새로 정하지 않고 그대로 쓴다.

| 이슈 1의 「만드는 것」 | 지금 코드 |
| --- | --- |
| `FeverSpecSO`(`ClicksToFever`, `Duration`, `DamageMultiplier`, `Validate()`) | `Assets/01_Script/Outgame/Fever/4.Domain/FeverSpecSO.cs` 있음 |
| `Fever`, `IReadOnlyFever`(생성자, `ClickCount`, `IsFever`, `GaugeRatio`, `DamageMultiplier`), `Fever.AddClick()` | `4.Domain/Fever.cs`, `IReadOnlyFever.cs` 있음. `AddClick`은 늘 1 올리고 `true`, `DamageMultiplier`는 늘 1, `GaugeRatio`는 `ClickCount ÷ ClicksToFever` |
| `FeverManager`(`OnAwake` 검사, `Get()`, `AddClick()`, `OnFeverChanged`) | `3.Manager/FeverManager.cs` 있음. GameScene에 컴포넌트가 놓여 있다 |
| `Capybara.Hit`의 손 클릭 모으기 | `Ingame/Capybara/Capybara.cs` 있음. 골드·연출 뒤 `ClickType.Manual`이면 `FeverManager.Instance.AddClick()` |
| `UI_FeverGauge`(`Start` 구독, `OnDestroy` 해제, 피버 아닐 때 `Draw`) | `UI/Fever/UI_FeverGauge.cs` 있음. 프리팹 루트에 붙어 있고 `_normalFillSprite`, `_feverFillSprite`가 연결돼 있다 |
| `Assets/07_Data/FeverSpec.asset`(30 · 10 · 2) | 있음(30 · 10 · 2) |

파일 자리는 PRD ADR-7 표를 그대로 따른다. 새 파일은 없고 위 파일을 고친다. ADR과 다르게 정한 곳은 없다.

### `Assets/01_Script/Outgame/Fever/4.Domain/IReadOnlyFever.cs` (고침)
```csharp
// 피버 상태를 읽기만 하는 약속. 상태를 바꾸는 일은 FeverManager만 한다.
public interface IReadOnlyFever
{
    // 피버가 아닐 때 모은 손 클릭 수(0~피버까지 클릭 수)
    int ClickCount { get; }

    // 지금 피버 중인지
    bool IsFever { get; }

    // 피버가 끝날 때까지 남은 시간(초, 0 이상). 피버가 아니면 0
    float RemainingTime { get; }

    // 게이지가 찬 정도(0~1)
    float GaugeRatio { get; }

    // 지금 대미지에 곱할 값. 피버가 아니면 1
    double DamageMultiplier { get; }
}
```
- `RemainingTime`을 더한다(ADR-3 「상태: `RemainingTime`」, issue-1 「이슈 2에서 더한다」).

### `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` (고침)
```csharp
// 피버 기획 값을 들고, 손 클릭을 모아 피버를 시작하며, 게이지 비율과 대미지 배율을 계산하는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpecSO _spec;

    public int ClickCount { get; private set; }
    public bool IsFever { get; private set; }

    // 피버가 아니면 0. 피버를 시작할 때 피버 시간으로 둔다(줄이는 것은 이슈 3의 Tick)
    public float RemainingTime { get; private set; }

    // 피버 중이면 남은 시간 ÷ 피버 시간, 아니면 모은 클릭 수 ÷ 피버까지 클릭 수
    public float GaugeRatio { get; }

    // 피버 중이면 기획 값의 배율, 아니면 1
    public double DamageMultiplier { get; }

    public Fever(FeverSpecSO spec);

    public bool AddClick();
}
```
- `AddClick` 규칙(ADR-4, spec-fixed 5장):
  1. 피버 중이면 아무것도 바꾸지 않고 `false`.
  2. 아니면 `ClickCount`를 1 올린다.
  3. `ClickCount`가 `ClicksToFever`에 닿으면 `IsFever = true`, `RemainingTime = Duration`.
  4. `true`를 돌려준다.
- 피버가 시작돼도 `ClickCount`는 피버까지 클릭 수(30) 그대로 둔다. 0으로 되돌리는 것은 피버가 끝날 때다(ADR-4 `Tick`, 이슈 3).
- 실패하는 경우:
  - 생성자: 이슈 1 그대로(`spec`이 `null`이면 `ArgumentNullException`).
  - `AddClick`: 피버 중이면 `false`를 돌려주고 `ClickCount`, `IsFever`, `RemainingTime`을 바꾸지 않는다(ADR-4 「피버를 연달아 쌓기」는 Out of Scope).
- 배율과 시간은 코드에 박지 않고 `_spec.DamageMultiplier`, `_spec.Duration`, `_spec.ClicksToFever`에서 읽는다.
- `GaugeRatio`는 `float` 나눗셈이다. 테스트는 `Within(1e-6f)`처럼 오차를 두고 본다.
- 테스트가 값을 넣는 방법: issue-1과 같다. `ScriptableObject.CreateInstance<FeverSpecSO>()` 뒤 `JsonUtility.FromJsonOverwrite`로 기획 값을 만들어(`FeverTests.CreateSpec`) 생성자에 넘기고, 클릭은 `AddClick()`을 N번 부른다. 테스트만을 위한 public setter는 만들지 않는다.

### `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` (고침)
```csharp
// 피버 기획 값을 검사해 피버 상태를 들고, 손 클릭을 모으면 알리며, 지금 대미지 배율을 내보내는 싱글톤 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    // 지금 대미지에 곱할 값. 엔티티의 DamageMultiplier를 그대로 돌려준다
    public double DamageMultiplier { get; }

    // 이슈 1 그대로: _spec, _fever, OnFeverChanged, OnAwake, Get, AddClick
}
```
- `DamageMultiplier`는 get 프로퍼티(`=> _fever.DamageMultiplier`)다. ADR-4 「읽기: `Get()`, `DamageMultiplier`」.
- `AddClick`은 고치지 않는다. 30번째 클릭으로 피버가 시작될 때도 엔티티가 `true`를 돌려주므로 `OnFeverChanged`가 나가고, 화면이 피버 그림으로 다시 그린다. 피버 중 손 클릭은 `false`라 이벤트가 나가지 않는다.
- 실패하는 경우: 없음. `OnAwake`가 실패해 `_fever`가 없으면 `NullReferenceException`이다(이슈 1의 `Get`·`AddClick`과 같다).
- EditMode 테스트 대상이 아니다(MonoBehaviour 싱글톤, 직렬화 필드 연결). 값은 엔티티 `DamageMultiplier` 시나리오가 덮고, 매니저를 거친 결과는 「4. Play로 확인」의 대미지 숫자로 본다.

### `Assets/01_Script/Ingame/Capybara/Capybara.cs` (고침)
```csharp
// 클릭으로 맞는 카피바라. 맞으면 피버 배율을 곱한 대미지만큼 골드를 올리고, 붙어 있는 연출을 모두 재생하며, 손 클릭이면 피버 게이지에 모은다.
[RequireComponent(typeof(FeedbackContainer))]
public class Capybara : MonoBehaviour
{
    public void Hit(ClickInfo clickInfo);
}
```
- 시그니처는 바뀌지 않는다. 본문 순서는 ADR-2 전체다.
  1. 대미지가 0 이하면 아무것도 하지 않는다(지금 그대로).
  2. `double multiplier = FeverManager.Instance.DamageMultiplier`를 먼저 읽는다.
  3. `new ClickInfo(clickInfo.Damage * multiplier, clickInfo.HitPosition, clickInfo.ClickType)`를 만든다.
  4. 새 `ClickInfo`의 대미지로 골드를 더하고(`CurrencyManager.Instance.Add`), 새 `ClickInfo`로 연출을 재생한다(`_feedbackContainer.PlayAll`). 대미지 숫자도 곱한 값이 뜬다(spec-fixed 6장).
  5. `ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다(지금 그대로).
- 2단계가 5단계보다 먼저라 30번째 클릭은 평소 대미지다(spec-fixed 6장).
- 실패하는 경우: 이슈 1 그대로. `FeverManager`가 씬에 없으면 `NullReferenceException`이다.
- `Clicker`, `AutoClicker`, `UpgradeManager`, `FeedbackContainer`, `DamageFloaterFeedback`은 고치지 않는다(ADR-2, ingame.md).
- EditMode 테스트 대상이 아니다(MonoBehaviour와 `CurrencyManager`·`FeverManager`·`FeedbackContainer` 싱글톤을 엮는 순서, PRD 「정의서와 다른 곳」과 6장). Play로 확인한다.

### `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` (고침)
```csharp
// 피버 상태가 바뀌면 게이지 채움, 그림, 글자, 배너를 다시 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    // 필드, Start, OnDestroy는 이슈 1 그대로
    private void Draw(IReadOnlyFever fever);
}
```
- `Draw`(ADR-8):
  - `_fill.fillAmount = GaugeRatio`(피버 중이면 엔티티가 남은 시간 ÷ 피버 시간을 준다).
  - `_fill.sprite`: `IsFever`면 `_feverFillSprite`(`FeverGaugeFill_Fever`), 아니면 `_normalFillSprite`.
  - 글자: `IsFever`면 「MAX!」, 아니면 `Mathf.FloorToInt(GaugeRatio * 100f)` + 「%」.
  - `_banner.SetActive(IsFever)`.
- 실패하는 경우: 없음. 연결이 빠지면 `NullReferenceException`이다(이슈 1과 같다).
- 새 필드는 없다. `_feverFillSprite`는 이슈 1에서 이미 연결돼 있다. 프리팹·씬 작업은 없다.
- EditMode 테스트 대상이 아니다(`FeverManager.Instance`가 있어야 그리고, `Draw`가 private이다). Play로 확인한다.

## 2. 테스트 시나리오

테스트 파일(PRD ADR-7): `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (엔티티 `Fever`, 이슈 1 테스트에 더한다)

따로 적지 않으면 기획 값은 「클릭 수 30, 시간 10, 배율 2」다. 「피버가 막 시작된 `Fever`」는 이 기획 값으로 만든 새 `Fever`에서 `AddClick()`을 30번 부른 것이다.

### 정상
- [x] [정상 1] Fever.AddClick — 29번 모은 Fever에서 30번째를 모으면 true를 돌려주고 IsFever는 true다
- [x] [정상 2] Fever.RemainingTime — 30번 모으면 10이다
- [x] [정상 3] Fever.GaugeRatio — 30번 모으면 1이다
- [x] [정상 4] Fever.DamageMultiplier — 30번 모으면 2다
- [x] [정상 5] Fever.DamageMultiplier — 클릭 수 30, 시간 10, 배율 3인 기획 값으로 만든 Fever에서 30번 모으면 3이다(배율을 코드에 박지 않는다)
- [x] [정상 6] Fever.RemainingTime — 클릭 수 30, 시간 5, 배율 2인 기획 값으로 만든 Fever에서 30번 모으면 RemainingTime 5, GaugeRatio 1이다(피버 시간을 코드에 박지 않는다)

### 경계
- [x] [경계 1] Fever.DamageMultiplier — 29번 모은 Fever(30번째 직전)면 1이고 IsFever는 false다 [이미 동작]
- [x] [경계 2] Fever.RemainingTime — 새로 만든 Fever와 29번 모은 Fever 모두 0이다(피버가 아니면 0)
- [x] [경계 3] Fever.AddClick — 클릭 수 1, 시간 10, 배율 2인 기획 값으로 만든 Fever에서 1번 모으면 true이고 IsFever true, DamageMultiplier 2다
- [x] [경계 4] Fever.ClickCount — 30번째 클릭으로 피버가 시작되면 ClickCount는 30이다(피버 중에는 0으로 되돌리지 않는다)

### 예외
- [x] [예외 1] Fever.AddClick — 피버가 막 시작된 Fever에서 5번 더 모으면 5번 모두 false다
- [x] [예외 2] Fever.AddClick — 피버가 막 시작된 Fever에서 5번 더 모아도 ClickCount 30, RemainingTime 10, GaugeRatio 1, IsFever true, DamageMultiplier 2 그대로다

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 손 클릭을 29번 모은 `Fever`, When 대미지 배율을 읽는다, Then 1이다. When 이어서 30번째 클릭을 모은다, Then 모으기가 성공하고, 피버이며, 남은 시간 10, 게이지 비율 1, 대미지 배율 2다 | 경계 1, 정상 1, 정상 2, 정상 3, 정상 4 |
| Given 피버가 막 시작된 `Fever`, When 손 클릭을 5번 더 모은다, Then 모으기가 모두 실패(`false`)이고, 남은 시간 10, 게이지 비율 1, 피버 그대로다 | 예외 1, 예외 2 |
| Given 클릭 수 1, 시간 10, 배율 2인 기획 값으로 만든 `Fever`, When 손 클릭을 1번 모은다, Then 피버가 시작되고 대미지 배율은 2다 | 경계 3 |
| Given 클릭 수 30, 시간 10, 배율 3인 기획 값으로 만든 `Fever`, When 손 클릭을 30번 모은다, Then 대미지 배율은 3이다(배율을 코드에 박지 않는다) | 정상 5 |

완료 조건 밖에서 더한 시나리오와 이유:
- 정상 6: 남은 시간과 피버 중 게이지 비율이 피버 시간을 코드에 박지 않고 기획 값에서 읽는지 확인한다(정상 5의 배율과 짝).
- 경계 2: 시그니처의 「피버가 아니면 `RemainingTime`은 0」을 고정한다.
- 경계 4: ADR-4의 「피버 시작 때 `ClickCount`는 그대로, 끝날 때 0」을 고정한다. 이슈 3의 피버 끝(`ClickCount` 0)과 짝을 이룬다.
- 예외 2: 피버 중 모으기 실패가 상태를 하나도 바꾸지 않는지(`ClickCount`, 배율 포함) 확인한다.

#### 이미 동작
- 경계 1: 지금 `Fever.DamageMultiplier`는 늘 1이고 `IsFever`는 늘 `false`다. 29번 모은 상태는 이슈 1의 경계 7이 같은 값을 확인해 통과하고 있다.

#### EditMode로 확인할 수 있는 것과 없는 것

| 대상 | EditMode | 근거 |
| --- | --- | --- |
| `Fever`(`AddClick`의 피버 시작·피버 중 실패, `RemainingTime`, 피버 중 `GaugeRatio`·`DamageMultiplier`) | 한다 | 매니저·생명주기에 기대지 않는 일반 클래스다(ADR-3, ADR-4). |
| `IReadOnlyFever.RemainingTime` | 한다(간접) | `Fever`가 구현하는 프로퍼티라 `Fever` 시나리오가 덮는다. |
| `FeverManager.DamageMultiplier` | 하지 않는다 | `SingletonBehaviour`의 `OnAwake`와 직렬화 필드 연결에 기댄다. 값은 엔티티 `DamageMultiplier`를 그대로 넘기므로 엔티티 시나리오가 규칙을 덮고, 매니저를 거친 결과는 Play의 대미지 숫자로 본다(PRD 6장). |
| `Capybara.Hit`의 배율 곱하기와 순서(30번째는 평소, 그다음 두 배, 오리 공격 두 배) | 하지 않는다 | MonoBehaviour와 `CurrencyManager`·`FeverManager`·`FeedbackContainer`를 엮는 순서다(PRD 「정의서와 다른 곳」, ADR-2 Consequences, 6장). 「4. Play로 확인」의 대미지 숫자·골드 조건으로 본다. |
| `UI_FeverGauge.Draw`의 피버 중 그리기(그림, 「MAX!」, 배너) | 하지 않는다 | `FeverManager.Instance`가 있어야 그리고 `Draw`가 private이다. 테스트만을 위해 열지 않는다(CLAUDE.md, ADR-8). 화면은 PRD 6장대로 Play로 확인한다. |

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 게이지가 「96%」(29번)인 상태, When 카피바라를 손으로 1번 더 누른다, Then 「FEVER MODE」 배너가 켜지고, 게이지가 `FeverGaugeFill_Fever` 그림으로 가득 차며, 글자는 「MAX!」다.
- [ ] Given 게이지가 「96%」인 상태, When 30번째로 누른다, Then 그 클릭의 대미지 숫자는 「1」이고 골드가 1 는다. When 이어서 한 번 더 누른다, Then 대미지 숫자는 「2」이고 골드가 2 는다.
- [ ] Given 피버 중, When 오리가 공격한다, Then 오리의 대미지 숫자는 「2」이고 골드가 2 는다.
- [ ] Given 피버 중, When 카피바라를 손으로 여러 번 누른다, Then 게이지 그림과 「MAX!」 글자가 그대로다(게이지가 더 차지 않는다).
- [ ] Given 피버가 아닌 상태, When 오리가 공격한다, Then 오리의 대미지 숫자는 「1」이다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 4 · Play 5 |
| 시나리오 | OK | 정상 6 · 경계 4 · 예외 2, 이미 동작 1 |
| Red | OK | 새 테스트 12개 중 8개는 있는 코드가 아직 그 일을 하지 않아서 실패했다. 4개는 처음부터 통과했다(경계 1은 [이미 동작]). 표시 없이 통과한 3개(경계 2·정상 3·경계 4)는 이미 맞는 기존 동작을 고정하는 테스트라 멈추지 않았다. 검증 단계도 가짜 통과가 아니라고 판단했다 |
| Green | OK | 1번째 시도, 142개 통과 |
| 구현 | OK | `FeverManager.DamageMultiplier`, `Capybara.Hit`의 ADR-2 순서, 피버 중 게이지 그리기. 연결할 것 0 |
| Play | OK | 통과 5 |
| 검증 | OK | EditMode 조건 4개 모두 충족, ADR-2 순서 맞음, 배율을 코드에 박지 않음 |
| Refactor | OK | 고친 것 0 |
| 커밋 | OK | 이 커밋 |

### Play 확인 결과

캡처는 `docs/features/fever/play/issue-2-{번호}.png`이다. 29번까지는 `FeverManager.AddClick()`을 script_eval로 불러 채웠고, 30번째부터는 실제 입력 경로로 눌렀다. 오리 공격이 섞이지 않게 `AutoClicker`의 시간을 조절했다.

- [x] 1. 30번째 클릭에 배너가 켜지고, 피버 그림으로 가득 차며 「MAX!」가 된다
- [x] 2. 30번째는 +1(골드 1), 다음 클릭은 +2(골드 2)
- [x] 3. 피버 중 오리 공격은 +2(골드 2)
- [x] 4. 피버 중 손 클릭 5번에도 게이지가 그대로다(`OnFeverChanged` 0번)
- [x] 5. 피버가 아닐 때 오리 공격은 +1
