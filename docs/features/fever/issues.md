# 피버 모드 이슈 목록

- 기준 문서: `prd.md`(정의서와 다르면 PRD를 따른다), `spec-fixed.md`
- **나누는 원칙:** 수직 슬라이스로 나눈다. 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있어야 한다.
- **완료 조건:** Given-When-Then으로 적고, 두 묶음으로 나눈다.
  - **EditMode 테스트:** 다음 단계(TDD)에서 실패하는 테스트로 먼저 옮긴다.
  - **Play로 확인:** EditMode로 확인할 수 없는 것이다. 값은 PRD 6장대로 기획 값 그대로(30번, 10초, 2배) 확인한다.
- 완료 조건의 기획 값은 따로 적지 않으면 「피버까지 클릭 수 30, 피버 시간 10초, 대미지 배율 2」인 `FeverSpecSO`다.
- Play 조건의 대미지는 업그레이드를 사지 않은 계정(클릭 파워 1, 자동 파워 1) 기준이다.

## 순서

| # | 이슈 | 이 이슈만 끝내도 보여 줄 수 있는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 손으로 누르면 피버 게이지가 찬다 | 카피바라를 손으로 누를 때마다 게이지와 「N%」가 1/30씩 오른다. 오리 공격으로는 오르지 않는다 | 없음 |
| 2 | 30번이면 피버 시작, 대미지 두 배 | 30번째 클릭에 「FEVER MODE」 배너가 뜨고 게이지가 피버 그림과 「MAX!」로 바뀐다. 그다음 손 클릭과 오리 공격의 대미지 숫자와 골드가 두 배다 | 1의 엔티티, 기획 값, 매니저, `Capybara` 연결, 게이지 화면 |
| 3 | 10초 동안 줄다가 끝나면 비고 다시 모은다 | 피버 중 게이지가 10초에 걸쳐 줄어들고, 끝나면 배너가 사라지고 「0%」 빈 게이지로 돌아와 다시 모인다 | 2의 피버 상태, 배율, 피버 화면 |

---

## 이슈 1. 손으로 누르면 피버 게이지가 찬다

### 설명
카피바라를 손으로 누를 때마다 모은 클릭 수가 1 오르고, `UI_FeverGauge`의 `Fill`과 `Percent`(「N%」, 버림)가 그만큼 찬다. 오리 공격과 UI 위 누름은 채우지 않는다. 피버 기획 값 에셋이 잘못되면 게임을 시작할 때 오류로 알린다. 아직 피버는 시작되지 않는다(30번째 클릭부터의 동작은 이슈 2에서 만든다). 그래서 이 이슈의 Play 확인은 29번까지만 누른다.

### 만드는 것
- **Domain:**
  - `FeverSpecSO`: `ClicksToFever`, `Duration`, `DamageMultiplier`, `Validate()`(ADR-6)
  - `Fever`, `IReadOnlyFever`(ADR-3): 생성자(`FeverSpecSO`, `null`이면 예외), `ClickCount`, `IsFever`, `GaugeRatio`, `DamageMultiplier`(피버가 아니면 1)
  - `Fever.AddClick()`: 모은 클릭 수 1 올리기(ADR-4). 피버까지 클릭 수에 닿을 때의 피버 시작은 이슈 2에서 더한다.
- **Manager:** `FeverManager`
  - `OnAwake`에서 기획 값 에셋이 연결됐는지 확인하고 `Validate()`를 부른 뒤 `Fever`를 만든다.
  - `Get()`, `AddClick()`(성공하면 `OnFeverChanged`), `event Action<IReadOnlyFever> OnFeverChanged`
- **인게임:** `Capybara.Hit`
  - `ClickType.Manual`이면 골드와 연출 뒤에 `FeverManager.Instance.AddClick()`을 부른다(ADR-2의 5단계). 배율 곱하기는 이슈 2에서 더한다.
- **UI:** `UI_FeverGauge`(ADR-8)
  - `Start`에서 구독하고 지금 상태로 그리며, `OnDestroy`에서 해제한다.
  - 피버가 아닐 때의 그리기: `fillAmount = GaugeRatio`, 그림 `Main_FeverGaugeFill`, 글자 「N%」, 배너 끔.
- **데이터:** `Assets/07_Data/FeverSpec.asset`(30 · 10 · 2)
- **Unity 에디터 작업:**
  - `FeverManager` 오브젝트를 GameScene의 `--- Manager ---` 아래에 두고 `FeverSpec.asset`을 연결한다.
  - `UI_FeverGauge` 프리팹 루트에 `UI_FeverGauge` 컴포넌트를 붙이고 `Fill`, `Percent`, `Banner`, 평소 그림, 피버 그림을 연결한다.

### 완료 조건

**EditMode 테스트**
- Given 클릭 수 30, 시간 10, 배율 2인 기획 값, When 검사한다, Then 오류가 없다.
- Given 클릭 수가 0인 기획 값, When 검사한다, Then 클릭 수가 잘못됐다는 예외가 난다.
- Given 시간이 0인 기획 값, When 검사한다, Then 시간이 잘못됐다는 예외가 난다.
- Given 배율이 0.5인 기획 값, When 검사한다, Then 배율이 잘못됐다는 예외가 난다.
- Given 클릭 수 0이면서 시간 -1인 기획 값, When 검사한다, Then 두 문제가 한 번의 예외에 함께 담긴다.
- Given 기획 값 없이(`null`), When `Fever`를 만든다, Then 예외가 난다.
- Given 새로 만든 `Fever`, When 상태를 읽는다, Then 모은 클릭 수 0, 게이지 비율 0, 피버 아님, 대미지 배율 1이다.
- Given 새로 만든 `Fever`, When 손 클릭을 1번 모은다, Then 모은 클릭 수 1, 게이지 비율 1/30이고 모으기가 성공(`true`)이다.
- Given 새로 만든 `Fever`, When 손 클릭을 29번 모은다, Then 모은 클릭 수 29, 게이지 비율 29/30이고 피버가 아니며 대미지 배율은 1이다.

**Play로 확인**
- Given 로그인해 GameScene에 들어온 상태, When 화면을 본다, Then 피버 게이지가 비어 있고 글자는 「0%」, 배너는 꺼져 있다.
- Given 빈 게이지, When 카피바라를 손으로 1번 누른다, Then 게이지가 조금 차고 글자가 「3%」가 된다.
- Given 빈 게이지, When 카피바라를 손으로 15번 누른다, Then 게이지가 절반 차고 글자가 「50%」가 된다.
- Given 게이지가 「50%」인 상태, When 누르지 않고 5초 기다린다(오리가 그동안 공격한다), Then 게이지와 글자가 그대로다.
- Given 게이지가 「50%」인 상태, When 업그레이드 버튼 같은 UI 위를 누른다, Then 게이지가 오르지 않는다.
- Given `FeverSpec.asset`의 클릭 수를 0으로 바꾼 상태, When Play를 누른다, Then Console에 피버 기획 값 오류가 나온다(확인 뒤 30으로 되돌린다).

---

## 이슈 2. 30번이면 피버 시작, 대미지 두 배

### 설명
30번째 손 클릭을 모으는 순간 피버가 시작된다. 그 클릭은 평소 대미지이고, 그다음 손 클릭과 오리 공격부터 대미지와 골드가 두 배다(ADR-2 순서). 피버 중에는 손 클릭을 해도 게이지가 차지 않는다. 화면은 배너가 켜지고 게이지가 `FeverGaugeFill_Fever` 그림, 「MAX!」 글자로 바뀐다. 피버가 끝나는 것은 이슈 3에서 만든다. 이 이슈까지만 끝낸 상태에서는 피버가 끝나지 않고 이어진다.

### 만드는 것
- **Domain:** `Fever`
  - `AddClick()`: 피버까지 클릭 수에 닿으면 피버를 시작하고 `RemainingTime`을 피버 시간으로 둔다. 피버 중이면 바꾸지 않고 `false`.
  - `RemainingTime`, `IsFever`, `DamageMultiplier`(피버 중 기획 값), 피버 중 `GaugeRatio`(남은 시간 ÷ 피버 시간)
- **Manager:** `FeverManager.DamageMultiplier`
- **인게임:** `Capybara.Hit`
  - 처음에 `FeverManager.Instance.DamageMultiplier`를 읽어 두고, 대미지에 곱한 새 `ClickInfo`로 골드와 연출을 처리한다. 그 뒤 손 클릭이면 모은다(ADR-2 순서 전체).
- **UI:** `UI_FeverGauge`
  - 피버 중 그리기: 그림 `FeverGaugeFill_Fever`, 글자 「MAX!」, 배너 켬, `fillAmount = GaugeRatio`

### 완료 조건

**EditMode 테스트**
- Given 손 클릭을 29번 모은 `Fever`, When 대미지 배율을 읽는다, Then 1이다. When 이어서 30번째 클릭을 모은다, Then 모으기가 성공하고, 피버이며, 남은 시간 10, 게이지 비율 1, 대미지 배율 2다.
- Given 피버가 막 시작된 `Fever`, When 손 클릭을 5번 더 모은다, Then 모으기가 모두 실패(`false`)이고, 남은 시간 10, 게이지 비율 1, 피버 그대로다.
- Given 클릭 수 1, 시간 10, 배율 2인 기획 값으로 만든 `Fever`, When 손 클릭을 1번 모은다, Then 피버가 시작되고 대미지 배율은 2다.
- Given 클릭 수 30, 시간 10, 배율 3인 기획 값으로 만든 `Fever`, When 손 클릭을 30번 모은다, Then 대미지 배율은 3이다(배율을 코드에 박지 않는다).

**Play로 확인**
- Given 게이지가 「96%」(29번)인 상태, When 카피바라를 손으로 1번 더 누른다, Then 「FEVER MODE」 배너가 켜지고, 게이지가 `FeverGaugeFill_Fever` 그림으로 가득 차며, 글자는 「MAX!」다.
- Given 게이지가 「96%」인 상태, When 30번째로 누른다, Then 그 클릭의 대미지 숫자는 「1」이고 골드가 1 는다. When 이어서 한 번 더 누른다, Then 대미지 숫자는 「2」이고 골드가 2 는다.
- Given 피버 중, When 오리가 공격한다, Then 오리의 대미지 숫자는 「2」이고 골드가 2 는다.
- Given 피버 중, When 카피바라를 손으로 여러 번 누른다, Then 게이지 그림과 「MAX!」 글자가 그대로다(게이지가 더 차지 않는다).
- Given 피버가 아닌 상태, When 오리가 공격한다, Then 오리의 대미지 숫자는 「1」이다.

---

## 이슈 3. 10초 동안 줄다가 끝나면 비고 다시 모은다

### 설명
피버 중 `FeverManager.Update`가 `Tick(Time.deltaTime)`으로 남은 시간을 줄이고 매 프레임 `OnFeverChanged`를 낸다(ADR-5). 게이지는 남은 시간에 맞춰 줄어든다. 남은 시간이 0이 되면 피버가 끝나고, 모은 클릭 수가 0이 되며, 대미지 배율은 1로 돌아간다. 화면은 배너를 끄고 평소 그림, 「0%」 빈 게이지로 돌아온다. 그다음 손 클릭부터 다시 모은다.

### 만드는 것
- **Domain:** `Fever.Tick(float deltaTime)`(ADR-4)
  - 피버가 아니면 `false`. 피버 중이면 남은 시간을 줄이고 `true`.
  - 0 이하가 되면 남은 시간 0, 모은 클릭 수 0, 피버 아님.
- **Manager:** `FeverManager.Update`
  - `Tick(Time.deltaTime)`이 `true`면 `OnFeverChanged`를 낸다.
- **UI:** `UI_FeverGauge`
  - 새로 만들 것은 없다. 이슈 1·2의 그리기가 매 프레임 이벤트로 줄어드는 게이지와 피버 끝을 그리는지 확인한다.

### 완료 조건

**EditMode 테스트**
- Given 피버가 막 시작된 `Fever`, When 4초 흐른다, Then 흐름 처리가 성공(`true`)이고, 남은 시간 6, 게이지 비율 0.6이며, 피버이고 대미지 배율은 2다.
- Given 피버가 막 시작된 `Fever`, When 4초, 이어서 6초 흐른다, Then 피버가 끝나고, 남은 시간 0, 모은 클릭 수 0, 게이지 비율 0, 대미지 배율 1이다.
- Given 피버가 막 시작된 `Fever`, When 한 번에 12초 흐른다, Then 피버가 끝나고 남은 시간은 0이다(0 아래로 내려가지 않는다).
- Given 손 클릭을 15번 모은 피버 아닌 `Fever`, When 5초 흐른다, Then 흐름 처리가 실패(`false`)이고 모은 클릭 수 15, 게이지 비율 0.5 그대로다.
- Given 피버가 끝난 `Fever`, When 손 클릭을 1번 모은다, Then 모으기가 성공하고, 모은 클릭 수 1, 게이지 비율 1/30이다.
- Given 피버가 끝난 `Fever`, When 손 클릭을 30번 모은다, Then 다시 피버가 시작되고 남은 시간은 10이다.

**Play로 확인**
- Given 피버가 막 시작된 상태, When 지켜본다, Then 게이지가 약 10초에 걸쳐 끊기지 않고 줄어들며, 그동안 글자는 「MAX!」, 배너는 켜져 있다.
- Given 피버가 시작되고 약 10초가 지난 상태, When 화면을 본다, Then 배너가 꺼지고, 게이지가 `Main_FeverGaugeFill` 그림으로 비며, 글자는 「0%」다.
- Given 피버가 끝난 상태, When 카피바라를 손으로 1번 누른다, Then 대미지 숫자는 「1」이고, 게이지가 「3%」가 된다. 오리 대미지 숫자도 「1」로 돌아온다.
- Given 피버가 한 번 끝난 상태, When 다시 30번 누른다, Then 피버가 다시 시작되고 약 10초 뒤 끝난다.
- Given 피버 중, When 출석 창을 열어 둔 채 기다린다, Then 피버 시간이 멈추지 않고, 피버가 시작되고 약 10초 뒤 끝난다.
- Given 피버 중, When Play를 멈췄다가 다시 Play한다, Then 게이지는 「0%」, 배너는 꺼진 처음 상태다(저장하지 않는다).
