# 이슈 3. 10초 동안 줄다가 끝나면 비고 다시 모은다

- 기준 문서: `issues.md` 이슈 3, `prd.md`(ADR-4, ADR-5)
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)

## 1. 시그니처

이슈 3의 「만드는 것」만 다룬다. Domain은 `Fever.Tick`, Manager는 `FeverManager.Update`, UI는 새로 만들 것 없이 이슈 1·2의 `Draw`를 그대로 쓴다.

### 앞 이슈(이슈 1·2)에서 이미 있는 것

지금 코드에서 확인했다. 새로 정하지 않고 그대로 쓴다.

| 앞 이슈의 「만드는 것」 | 지금 코드 |
| --- | --- |
| (이슈 2) `Fever.AddClick()`의 피버 시작과 피버 중 `false` | `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` 있음. 피버 중이면 `false`, 닿으면 `IsFever = true`, `RemainingTime = _spec.Duration` |
| (이슈 2) `RemainingTime`, `IsFever`, 피버 중 `DamageMultiplier`(기획 값), 피버 중 `GaugeRatio`(남은 시간 ÷ 피버 시간) | `Fever.cs`, `IReadOnlyFever.cs` 있음. `RemainingTime`은 `private set`, `GaugeRatio`·`DamageMultiplier`는 `IsFever`로 나뉘는 계산 프로퍼티 |
| (이슈 2) `FeverManager.DamageMultiplier` | `3.Manager/FeverManager.cs` 있음(`=> _fever.DamageMultiplier`) |
| (이슈 2) `Capybara.Hit`의 배율 곱하기(ADR-2 순서) | `Ingame/Capybara/Capybara.cs` 있음. 처음에 `FeverManager.Instance.DamageMultiplier`를 읽고, 손 클릭이면 끝에 `AddClick()` |
| (이슈 2) `UI_FeverGauge`의 피버 중 그리기 | `UI/Fever/UI_FeverGauge.cs` 있음. `Draw`가 `fillAmount = GaugeRatio`, 그림·글자·배너를 `IsFever`로 고른다 |

파일 자리는 PRD ADR-7 표를 그대로 따른다. 새 파일은 없고 `Fever.cs`, `FeverManager.cs`를 고친다. ADR과 다르게 정한 곳은 없다.

### `Assets/01_Script/Outgame/Fever/4.Domain/Fever.cs` (고침)
```csharp
// 피버 기획 값을 들고, 손 클릭을 모아 피버를 시작하고, 흐른 시간으로 피버를 끝내며, 게이지 비율과 대미지 배율을 계산하는 피버 엔티티.
public class Fever : IReadOnlyFever
{
    // 이슈 1·2 그대로: _spec, ClickCount, IsFever, RemainingTime, GaugeRatio, DamageMultiplier, 생성자, AddClick

    public bool Tick(float deltaTime);
}
```
- `Tick` 규칙(ADR-4, spec-fixed 5장 「시간이 흐를 때」):
  1. 피버가 아니면 아무것도 바꾸지 않고 `false`.
  2. 피버 중이면 `RemainingTime`에서 `deltaTime`을 뺀다.
  3. `RemainingTime`이 0 이하가 되면 `RemainingTime = 0`, `ClickCount = 0`, `IsFever = false`(피버 끝).
  4. 피버 중이었으면(끝나는 호출 포함) `true`를 돌려준다. 그래서 매니저가 피버가 끝나는 프레임에도 이벤트를 낸다(ADR-4 「피버가 끝나는 프레임에 낸다」).
- 피버가 끝나면 `GaugeRatio`는 `ClickCount ÷ ClicksToFever = 0`, `DamageMultiplier`는 1이 된다(이슈 1·2의 계산 프로퍼티 그대로).
- 피버 시간과 배율은 코드에 박지 않는다. `RemainingTime`의 시작 값은 이슈 2의 `AddClick`이 `_spec.Duration`으로 둔다.
- `IReadOnlyFever`에는 `Tick`을 넣지 않는다(상태를 바꾸는 메서드라 읽기 전용 약속에 두지 않는다, ADR-3).
- 실패하는 경우:
  - `Tick`: 피버가 아니면(새로 만든 `Fever`, 클릭만 모은 `Fever`, 피버가 끝난 `Fever`) `false`를 돌려주고 `ClickCount`, `IsFever`, `RemainingTime`을 바꾸지 않는다(spec-fixed 1장 「피버가 아닐 때 게이지는 줄지 않는다」).
  - `Tick`: 한 번에 남은 시간보다 긴 시간이 흘러도 `RemainingTime`은 0 아래로 내려가지 않는다(spec-fixed 5장).
  - 예외는 던지지 않는다. `deltaTime`은 `Time.deltaTime`(0 이상)만 들어오고, ADR-4·spec-fixed가 음수·NaN 검사를 정하지 않았으므로 따로 막지 않는다.
- 테스트가 값을 넣는 방법: issue-1·2와 같다. `ScriptableObject.CreateInstance<FeverSpecSO>()` 뒤 `JsonUtility.FromJsonOverwrite`로 기획 값을 만들어(`FeverTests.CreateSpec`) 생성자에 넘기고, 클릭은 `AddClick()`을 N번, 시간은 `Tick(초)`로 넘긴다. 테스트만을 위한 public setter는 만들지 않는다.

### `Assets/01_Script/Outgame/Fever/3.Manager/FeverManager.cs` (고침)
```csharp
// 피버 기획 값을 검사해 피버 상태를 들고, 손 클릭과 흐른 시간으로 바뀐 상태를 알리며, 지금 대미지 배율을 내보내는 싱글톤 매니저.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    // 손 클릭이 모였을 때, 피버 중 매 프레임, 피버가 끝나는 프레임에 낸다.
    public event Action<IReadOnlyFever> OnFeverChanged;

    // 이슈 1·2 그대로: _spec, _fever, DamageMultiplier, OnAwake, Get, AddClick

    private void Update();
}
```
- `Update`(ADR-5): `_fever.Tick(Time.deltaTime)`이 `true`면 `OnFeverChanged?.Invoke(_fever)`. `false`(피버 아님)면 아무것도 하지 않는다.
- `Time.deltaTime`을 쓰므로 앱이 멈춘 동안은 시간이 흐르지 않고, 팝업이 열려 있어도 흐른다(spec-fixed 2장). `Time.unscaledDeltaTime`이나 기기 시계는 쓰지 않는다.
- `OnFeverChanged`의 주석만 「이슈 3부터 …」에서 위 문장으로 고친다. 이벤트 모양은 그대로다.
- 실패하는 경우: 없음. `OnAwake`가 실패해 `_fever`가 없으면 `NullReferenceException`이다(이슈 1·2의 `Get`·`AddClick`과 같다).
- EditMode 테스트 대상이 아니다(Unity 생명주기 `Update`와 `Time.deltaTime`, 직렬화 필드 연결에 기댄다. PRD ADR-5 Consequences, 「정의서와 다른 곳」). 규칙은 `Fever.Tick` 시나리오가 덮고, 매 프레임 이벤트는 「4. Play로 확인」의 줄어드는 게이지로 본다.

### `Assets/01_Script/UI/Fever/UI_FeverGauge.cs` (고치지 않음)
```csharp
// 피버 상태가 바뀌면 게이지 채움, 그림, 글자, 배너를 다시 그리는 UI 클래스.
public class UI_FeverGauge : MonoBehaviour
{
    // 이슈 1·2 그대로: 필드, Start(구독 + 한 번 그리기), OnDestroy(해제)
    private void Draw(IReadOnlyFever fever);
}
```
- 새로 만들 것은 없다. 지금 `Draw`가 아래를 이미 그린다는 것을 코드로 확인했다.
  - 피버 중 매 프레임 이벤트: `fillAmount = GaugeRatio`(남은 시간 ÷ 피버 시간)라 게이지가 줄어든다. 그림 `_feverFillSprite`, 「MAX!」, 배너 켬은 그대로다.
  - 피버가 끝나는 프레임의 이벤트: `IsFever == false`, `GaugeRatio == 0`이라 `fillAmount = 0`, 그림 `_normalFillSprite`, 「0%」, 배너 끔.
- `Update`에서 값을 읽지 않는다(outgame.md). 줄어드는 게이지는 매니저의 매 프레임 이벤트로만 그린다(ADR-5).
- 실패하는 경우: 없음(이슈 1·2와 같다).
- EditMode 테스트 대상이 아니다(`FeverManager.Instance`가 있어야 그리고, `Draw`가 private이다). Play로 확인한다.

## 2. 테스트 시나리오

테스트 파일(PRD ADR-7): `Assets/01_Script/Tests/Editor/Fever/FeverTests.cs` (엔티티 `Fever`, 이슈 1·2 테스트에 더한다)

따로 적지 않으면 기획 값은 「클릭 수 30, 시간 10, 배율 2」다. 「피버가 막 시작된 `Fever`」는 이 기획 값으로 만든 새 `Fever`에서 `AddClick()`을 30번 부른 것이다. 「피버가 끝난 `Fever`」는 피버가 막 시작된 `Fever`에서 `Tick(4f)`, `Tick(6f)`을 부른 것이다. `float` 값은 `Within(1e-6f)`처럼 오차를 두고 본다.

### 정상
- [x] [정상 1] Fever.Tick — 피버가 막 시작된 Fever에서 Tick(4)를 부르면 true를 돌려준다
- [x] [정상 2] Fever.RemainingTime — 피버가 막 시작된 Fever에서 4초 흐르면 RemainingTime 6, GaugeRatio 0.6이다
- [x] [정상 3] Fever.DamageMultiplier — 피버가 막 시작된 Fever에서 4초 흐르면 IsFever true이고 DamageMultiplier 2다
- [x] [정상 4] Fever.Tick — 피버가 막 시작된 Fever에서 4초, 이어서 6초 흐르면 IsFever false, RemainingTime 0, ClickCount 0, GaugeRatio 0, DamageMultiplier 1이다
- [x] [정상 5] Fever.AddClick — 피버가 끝난 Fever에서 1번 모으면 true를 돌려주고 ClickCount 1, GaugeRatio 1/30이다
- [x] [정상 6] Fever.AddClick — 피버가 끝난 Fever에서 30번 모으면 IsFever true이고 RemainingTime 10이다
- [x] [정상 7] Fever.Tick — 클릭 수 30, 시간 5, 배율 2인 기획 값으로 피버를 시작하고 2초 흐르면 RemainingTime 3, GaugeRatio 0.6이다(피버 시간을 코드에 박지 않는다)

### 경계
- [x] [경계 1] Fever.Tick — 피버가 막 시작된 Fever에서 Tick(4) 뒤 남은 시간과 같은 Tick(6)을 부르면 그 호출도 true를 돌려준다(피버가 끝나는 프레임에도 알린다)
- [x] [경계 2] Fever.Tick — 피버가 막 시작된 Fever에서 한 번에 Tick(12)를 부르면 true이고, IsFever false, RemainingTime 0이다(0 아래로 내려가지 않는다)
- [x] [경계 3] Fever.Tick — 피버가 막 시작된 Fever에서 Tick(0)을 부르면 true이고, RemainingTime 10, IsFever true 그대로다
- [x] [경계 4] Fever.AddClick — 피버가 끝난 Fever에서 29번 모으면 ClickCount 29, IsFever false, DamageMultiplier 1이다(0부터 다시 모은다)

### 예외
- [x] [예외 1] Fever.Tick — 손 클릭을 15번 모은 피버 아닌 Fever에서 Tick(5)를 부르면 false를 돌려준다
- [x] [예외 2] Fever.Tick — 손 클릭을 15번 모은 피버 아닌 Fever에서 5초 흘러도 ClickCount 15, GaugeRatio 0.5, IsFever false, RemainingTime 0 그대로다
- [x] [예외 3] Fever.Tick — 새로 만든 Fever에서 Tick(5)를 부르면 false이고 ClickCount 0, GaugeRatio 0, RemainingTime 0 그대로다
- [x] [예외 4] Fever.Tick — 피버가 끝난 Fever에서 Tick(3)을 부르면 false이고 ClickCount 0, RemainingTime 0, IsFever false 그대로다

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 피버가 막 시작된 `Fever`, When 4초 흐른다, Then 흐름 처리가 성공(`true`)이고, 남은 시간 6, 게이지 비율 0.6이며, 피버이고 대미지 배율은 2다 | 정상 1, 정상 2, 정상 3 |
| Given 피버가 막 시작된 `Fever`, When 4초, 이어서 6초 흐른다, Then 피버가 끝나고, 남은 시간 0, 모은 클릭 수 0, 게이지 비율 0, 대미지 배율 1이다 | 정상 4, 경계 1 |
| Given 피버가 막 시작된 `Fever`, When 한 번에 12초 흐른다, Then 피버가 끝나고 남은 시간은 0이다(0 아래로 내려가지 않는다) | 경계 2 |
| Given 손 클릭을 15번 모은 피버 아닌 `Fever`, When 5초 흐른다, Then 흐름 처리가 실패(`false`)이고 모은 클릭 수 15, 게이지 비율 0.5 그대로다 | 예외 1, 예외 2 |
| Given 피버가 끝난 `Fever`, When 손 클릭을 1번 모은다, Then 모으기가 성공하고, 모은 클릭 수 1, 게이지 비율 1/30이다 | 정상 5 |
| Given 피버가 끝난 `Fever`, When 손 클릭을 30번 모은다, Then 다시 피버가 시작되고 남은 시간은 10이다 | 정상 6 |

완료 조건 밖에서 더한 시나리오와 이유:
- 정상 7: 남은 시간이 피버 시간을 코드에 박지 않고 기획 값에서 줄어드는지 확인한다(이슈 2 정상 6과 짝).
- 경계 1: ADR-4 「피버가 끝나는 프레임에 낸다」를 엔티티 쪽에서 고정한다. 끝나는 `Tick`이 `false`면 매니저가 이벤트를 내지 않아 화면이 「0%」로 돌아오지 않는다.
- 경계 3: 피버 중 `Tick`은 흐른 시간이 0이어도 `true`라는 시그니처 규칙을 고정한다.
- 경계 4: 피버가 끝나면 `ClickCount`가 0으로 되돌아가 29번째에서는 아직 피버가 아님을 확인한다(이슈 2 경계 4와 짝).
- 예외 3, 예외 4: 시그니처 「실패하는 경우」의 피버 아닌 세 상태(새 `Fever`, 클릭만 모은 `Fever`, 피버가 끝난 `Fever`)를 모두 덮는다.

#### 이미 동작
- 없음. 모든 시나리오가 아직 없는 `Fever.Tick`을 부르거나(새 시나리오), 그것으로 피버를 끝낸 `Fever`를 쓴다. Red의 stub은 `NotImplementedException`을 던지므로 처음부터 통과할 시나리오가 없다.

#### EditMode로 확인할 수 있는 것과 없는 것

| 대상 | EditMode | 근거 |
| --- | --- | --- |
| `Fever.Tick`(시간 흐름, 피버 끝, 피버 아닐 때 `false`, 0 아래로 안 내려감) | 한다 | 시간을 인자로 받는 일반 클래스다(ADR-3, ADR-4). |
| 피버가 끝난 뒤 `AddClick`, `GaugeRatio`, `DamageMultiplier` | 한다 | 이슈 1·2의 엔티티 프로퍼티·메서드를 `Tick` 뒤에 읽는다. |
| `FeverManager.Update`의 매 프레임 `OnFeverChanged` | 하지 않는다 | Unity 생명주기 `Update`와 `Time.deltaTime`에 기댄다(PRD ADR-5 Consequences, 「정의서와 다른 곳」). 「4. Play로 확인」의 줄어드는 게이지로 본다. |
| 피버 끝 뒤 `Capybara.Hit` 대미지가 평소로 돌아옴 | 하지 않는다 | MonoBehaviour와 매니저를 엮는 일이다(ADR-2). 엔티티 배율 1은 정상 4가 덮고, 화면의 대미지 숫자는 Play로 본다. |
| `UI_FeverGauge.Draw`의 줄어드는 게이지와 피버 끝 그리기 | 하지 않는다 | `FeverManager.Instance`가 있어야 그리고 `Draw`가 private이다(ADR-8). Play로 확인한다. |
| 백그라운드·팝업 중 시간 흐름, Play를 다시 할 때 처음 상태 | 하지 않는다 | `Time.deltaTime`과 씬 다시 불러오기에 기댄다(spec-fixed 2장, 4장). Play로 확인한다. |

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 피버가 막 시작된 상태, When 지켜본다, Then 게이지가 약 10초에 걸쳐 끊기지 않고 줄어들며, 그동안 글자는 「MAX!」, 배너는 켜져 있다.
- [ ] Given 피버가 시작되고 약 10초가 지난 상태, When 화면을 본다, Then 배너가 꺼지고, 게이지가 `Main_FeverGaugeFill` 그림으로 비며, 글자는 「0%」다.
- [ ] Given 피버가 끝난 상태, When 카피바라를 손으로 1번 누른다, Then 대미지 숫자는 「1」이고, 게이지가 「3%」가 된다. 오리 대미지 숫자도 「1」로 돌아온다.
- [ ] Given 피버가 한 번 끝난 상태, When 다시 30번 누른다, Then 피버가 다시 시작되고 약 10초 뒤 끝난다.
- [ ] Given 피버 중, When 출석 창을 열어 둔 채 기다린다, Then 피버 시간이 멈추지 않고, 피버가 시작되고 약 10초 뒤 끝난다.
- [ ] Given 피버 중, When Play를 멈췄다가 다시 Play한다, Then 게이지는 「0%」, 배너는 꺼진 처음 상태다(저장하지 않는다).

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 6 · Play 6 |
| 시나리오 | OK | 정상 7 · 경계 4 · 예외 4, 이미 동작 0 |
| Red | OK | 새 테스트 15개 모두 구현이 없어서 실패, 기존 142개 통과 |
| Green | OK | 1번째 시도, 157개 통과 |
| 구현 | OK | `FeverManager.Update`. `UI_FeverGauge`는 바꿀 것이 없어 확인만 했다 |
| Play | OK | 통과 6 |
| 검증 | OK | EditMode 조건 6개 모두 충족, ADR-5 맞음 |
| Refactor | OK | 고친 것 0(피버 코드 전체를 보았다) |
| 커밋 | OK | 이 커밋 |

### Play 확인 결과

캡처는 `docs/features/fever/play/issue-3-{번호}.png`이다. `Time.timeScale`은 1에서 쟀다.

- [x] 1. 피버 중 게이지가 매 프레임 이벤트로 10초 동안 끊기지 않고 줄어들고, 「MAX!」와 배너는 그대로다
- [x] 2. 끝나면 배너가 꺼지고, 평소 그림에 「0%」다
- [x] 3. 끝난 뒤 손 클릭은 +1이고 게이지는 3%다. 오리 대미지는 +2에서 +1로 돌아온다
- [x] 4. 다시 30번 누르면 피버가 다시 시작되고 10.000초 뒤 끝난다
- [x] 5. 출석 창을 열어 둔 채로도 10초 뒤 끝난다
- [x] 6. 피버 중에 Play를 다시 시작하면 처음 상태다(저장하지 않음)
