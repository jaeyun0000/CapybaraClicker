# 피버 모드 PRD

- 기준 문서: `spec-original.md`(기능 정의서), `spec-fixed.md`(확정 스펙)
- 상태: 3장 기술 결정 ADR-1~ADR-8을 모두 정했다(엔티티형 구조 선택, 2026-12-08). 4장 Out of Scope를 확정했다. 만들면서 문제가 드러나면 해당 부분을 고친다.

> **정의서와 다르면 이 문서를 따른다.** `spec-original.md`와 `spec-fixed.md`는 고치지 않는다. 확정 스펙과 다르거나 더 구체적으로 정한 곳은 아래와 같다.
> - spec-fixed 「기술 결정 TODO」 T1~T8 → 3장 ADR-1~ADR-8로 모두 정했다.
> - 정의서 「카피바라를 누를 때마다 게이지가 찬다」: 손 클릭만, 피버가 아닐 때만 찬다(spec-fixed 1장). 피버 중에는 게이지가 남은 시간을 보여 준다.
> - 치기 처리 순서(spec-fixed 6장): `Capybara.Hit`를 고쳐 배율을 곱하고 손 클릭을 모은다(ADR-2). 「30번째 클릭은 평소 대미지」는 매니저와 `Capybara`를 엮는 순서라 EditMode 테스트로 확인하지 않는다. **Play로 확인**한다(`issues.md` 이슈 2). 엔티티의 배율 값 자체는 EditMode로 확인한다.
> - 줄어드는 게이지(spec-fixed 7장): 화면이 `Update`에서 읽지 않도록 매니저가 피버 중 **매 프레임** 변경 이벤트를 낸다(ADR-5). 이 동작은 Unity 생명주기라 **Play로 확인**한다(이슈 3).
> - 피버가 끝나는 프레임에 누른 클릭(spec-fixed 8장): 두 배인지 평소인지 맞추지 않으므로 완료 조건에 넣지 않는다.

## 1. 개요

### 목적
카피바라를 계속 누를 이유를 만든다. 손으로 30번 누르면 10초 동안 대미지와 골드가 두 배가 되어, 짧게 몰아 누르는 재미와 보상을 준다.

### 무엇을 만드나
- 손 클릭으로 차는 피버 게이지와, 가득 차면 10초 동안 이어지는 피버 모드
- 피버 중 손 클릭과 오리 공격의 대미지(와 골드) 두 배
- `UI_FeverGauge` 프리팹(게이지, 「FEVER MODE」 배너)에 붙는 화면 스크립트
- `Assets/07_Data`의 피버 기획 값 에셋

### 핵심 규칙 요약 (자세한 것은 `spec-fixed.md`)

| 항목 | 규칙 | spec-fixed |
| --- | --- | --- |
| 채우기 | 손 클릭만 1씩 모은다. 오리 공격은 채우지 않는다. 피버가 아닐 때 게이지는 줄지 않는다 | 1장 |
| 시작 | 30번째 손 클릭에서 피버 시작. 그 클릭은 평소 대미지 | 1장, 6장 |
| 피버 중 | 손 클릭·오리 공격 대미지와 골드 두 배. 눌러도 게이지는 차지 않는다 | 1장 |
| 시간 | 게임 시간으로 10초. 백그라운드에서는 멈춘다 | 2장 |
| 끝 | 모은 클릭 수 0, 배율 1. 다시 모은다 | 1장, 5장 |
| 기획 값 | 30번 · 10초 · 2배. 데이터 에셋에 두고 시작할 때 검사 | 3장 |
| 저장 | 하지 않는다. 들어올 때마다 0부터 | 4장 |
| 화면 | 평소 `Main_FeverGaugeFill` + 「N%」, 피버 중 `FeverGaugeFill_Fever` + 「MAX!」 + 배너, 남은 시간에 맞춰 줄어듦 | 7장 |

## 2. 사용자 스토리

- **US-1.** 플레이어로서, 카피바라를 손으로 누를 때마다 피버 게이지가 차는 것을 보고 싶다. 얼마나 더 누르면 피버가 되는지 알 수 있게.
- **US-2.** 플레이어로서, 게이지가 가득 차면 「FEVER MODE」 배너와 함께 피버가 시작되면 좋겠다. 피버가 시작된 것을 바로 알 수 있게.
- **US-3.** 플레이어로서, 피버 중에는 내 클릭과 오리 공격의 대미지와 골드가 두 배가 되면 좋겠다. 열심히 누른 보상을 받게.
- **US-4.** 플레이어로서, 피버 중에는 게이지가 남은 시간만큼 줄어드는 것을 보고 싶다. 피버가 언제 끝나는지 알 수 있게.
- **US-5.** 플레이어로서, 피버가 끝나면 게이지가 비고 다시 모을 수 있으면 좋겠다. 계속 피버를 노릴 수 있게.

## 3. 기술 결정

`spec-fixed.md`의 「기술 결정 TODO」 T1~T8을 ADR-1~ADR-8로 옮겼다. 결정마다 아래 네 요소로 적는다.

| 요소 | 적는 것 |
| --- | --- |
| Context | 왜 이 결정이 필요한가 |
| Decision | 무엇으로 정했나 |
| Alternatives | 고르지 않은 안과 고르지 않은 이유 |
| Consequences | 좋은 점과 단점 |

### ADR-1. 피버 코드의 자리 (T1)
- **Context:** 피버는 인게임(치기)과 화면(게이지) 사이에 걸쳐 있다. 상태를 들고 바뀌면 알리는 일을 어느 규칙(`ingame.md` / `outgame.md`)에 맞춰 둘지 정해야 한다.
- **Decision:**
  - 피버의 상태·규칙·매니저·화면은 **아웃게임 구조**를 따른다. `Assets/01_Script/Outgame/Fever/`에 `3.Manager`, `4.Domain`을, 화면은 `Assets/01_Script/UI/Fever/`에 둔다.
  - 저장하지 않으므로(spec-fixed 4장) `5.Repository`를 만들지 않는다. 매니저 하나로 끝나는 일만 있으므로 `2.UseCase`도 만들지 않는다.
  - 인게임은 `Capybara.Hit` 한 곳만 고친다(ADR-2). 인게임 코드가 매니저를 바로 부르는 것은 outgame 규칙의 예외로 허용돼 있다.
- **Alternatives:**
  - `Ingame/Fever`에 MonoBehaviour 하나로 상태, 시간, 화면 갱신을 모두 둔다: 파일은 적다. 하지만 규칙을 EditMode로 확인하기 어렵고, "매니저는 UI를 모르고 이벤트로 알린다"는 규칙과 어긋난다.
- **Consequences:**
  - 좋은 점: 출석·업그레이드와 같은 다섯 계층 모양이라 같은 눈으로 검수할 수 있다. 규칙이 Domain에 있어 EditMode로 확인한다.
  - 단점: 저장도 유스케이스도 없는 기능에 계층 폴더를 둔다. 인게임 상태가 `Outgame` 폴더에 들어가서 이름만 보고는 어색하다.

### ADR-2. 대미지 배율을 곱하는 곳과 손 클릭을 알리는 곳 (T2, T3)
- **Context:** 피버 중 손 클릭과 오리 공격의 대미지가 두 배가 되어야 하고, 손 클릭만 게이지를 채워야 한다. 30번째 클릭은 평소 대미지여야 한다(spec-fixed 6장).
- **Decision:** **`Capybara.Hit(ClickInfo)`를 고친다.** 처리 순서는 아래와 같다.
  1. 대미지가 0 이하면 아무것도 하지 않는다.
  2. `FeverManager.Instance.DamageMultiplier`를 먼저 읽는다.
  3. 대미지에 배율을 곱한 새 `ClickInfo`를 만든다(맞은 자리, 종류는 그대로).
  4. 새 `ClickInfo`의 대미지로 골드를 더하고 연출을 재생한다.
  5. `ClickType.Manual`이면 `FeverManager.Instance.AddClick()`을 부른다.
  - `Clicker`, `AutoClicker`, `UpgradeManager`는 고치지 않는다.
- **Alternatives:**
  - `Clicker`·`AutoClicker`가 `ClickInfo`를 만들 때 곱한다: 두 곳을 고쳐야 하고, 순서(배율 읽기 → 모으기)가 두 클래스로 나뉜다.
  - `UpgradeManager`의 `ClickPower`·`AutoPower`에 곱한다: 매니저가 다른 매니저를 알게 되고(outgame 규칙 위반), 업그레이드 화면의 파워 표시까지 두 배가 된다.
  - `Clicker`가 손 클릭을 알린다: UI 위 누름은 이미 걸러지지만, 배율을 읽는 곳(`Capybara`)과 모으는 곳이 달라 30번째 클릭 순서를 한 곳에서 볼 수 없다.
- **Consequences:**
  - 좋은 점: 대미지가 들어오는 한 곳(ingame 규칙)만 고친다. 대미지 숫자와 골드가 같은 값(배율을 곱한 값)을 쓴다. 30번째 클릭 순서가 메서드 하나에 보인다.
  - 단점: `Capybara`가 `FeverManager`를 알게 된다. 순서가 바뀌면 30번째 클릭이 두 배가 되는데, 이 순서는 `Capybara`(MonoBehaviour)와 매니저를 엮는 일이라 EditMode로 확인하기 어렵다. Play로 확인한다.

### ADR-3. 피버 상태의 모양 (T4)
- **Context:** 모은 클릭 수, 피버 중인지, 남은 시간을 어떤 모양으로 들지에 따라 매니저, 화면, 테스트의 모양이 따라간다.
- **Decision:** 엔티티 `Fever`(class)로 든다.
  - 만들 때 `FeverSpecSO`를 받는다. `null`이면 예외를 던진다(`Upgrade`가 `UpgradeSpec`을 받는 모양).
  - 상태: `ClickCount`(`int`, 0~피버까지 클릭 수), `IsFever`(`bool`), `RemainingTime`(`float`, 초, 0 이상)
  - 계산 값: `DamageMultiplier`(피버 중이면 기획 값, 아니면 1), `GaugeRatio`(spec-fixed 5장)
  - 상태는 자기 메서드(ADR-4의 `AddClick`, `Tick`)로만 바꾼다.
  - 매니저 밖으로는 읽기 전용 인터페이스 `IReadOnlyFever`로만 내보낸다.
- **Alternatives:**
  - 바뀌지 않는 값 객체 `readonly struct FeverState`와 정적 `FeverRules`: 값 비교로 테스트하기 쉽다. 하지만 정적 함수 모양이 프로젝트에 처음이고, 상태와 규칙이 두 곳으로 나뉜다.
  - 매니저 필드: 파일이 가장 적다. 하지만 규칙을 확인하려면 매니저(MonoBehaviour)를 띄워야 해서 EditMode 테스트가 어렵다.
- **Consequences:**
  - 좋은 점: `Upgrade` / `Attendance`와 같은 모양이다. 시간을 인자로 넘기므로 `Tick(4f)`처럼 EditMode로 확인할 수 있다.
  - 단점: 엔티티는 바뀌는 객체라 원본이 매니저 밖으로 새면 상태가 바뀔 수 있다. 읽기 전용 인터페이스로 막지만 형변환까지 막지는 못한다.

### ADR-4. 판단 규칙의 계산 주체와 매니저의 공개 동작 (T4 이어서)
- **Context:** 손 클릭 모으기, 시간 흐름, 피버 시작과 끝, 배율과 게이지 비율을 누가 계산하는지, 매니저가 무엇을 내보낼지 정해야 한다.
- **Decision:**
  - **엔티티 `Fever`가 규칙을 계산한다.**
    - `bool AddClick()`: 피버 중이면 `false`(아무것도 바꾸지 않음). 아니면 `ClickCount`를 1 올리고 `true`. 피버까지 클릭 수에 닿으면 `IsFever = true`, `RemainingTime = 피버 시간`.
    - `bool Tick(float deltaTime)`: 피버가 아니면 `false`. 피버 중이면 `RemainingTime`을 줄이고 `true`. 0 이하가 되면 `RemainingTime = 0`, `ClickCount = 0`, `IsFever = false`.
    - `double DamageMultiplier`, `float GaugeRatio`: spec-fixed 5장.
  - **`FeverManager`(`SingletonBehaviour<FeverManager>`)의 공개 동작:**
    - 읽기: `Get()`(→ `IReadOnlyFever`), `DamageMultiplier`
    - 바꾸기: `AddClick()`. 엔티티가 `true`를 돌려주면 이벤트를 낸다.
    - 시간: `Update`에서 `Tick(Time.deltaTime)`을 부르고, `true`면 이벤트를 낸다(ADR-5).
  - **이벤트:** `event Action<IReadOnlyFever> OnFeverChanged` 하나. 클릭이 모일 때, 피버 중 매 프레임, 피버가 끝나는 프레임에 낸다. 화면은 이 이벤트 하나로 게이지, 글자, 그림, 배너를 모두 다시 그린다.
- **Alternatives:**
  - 시작·끝 이벤트를 따로 둔다(`OnFeverStarted`, `OnFeverEnded`): 연출을 붙이기 쉽다. 하지만 이번에 연출이 없고(4장), 화면이 상태 하나로 모두 그릴 수 있어 이벤트가 늘기만 한다.
  - 매니저가 직접 계산: 매니저 없이 테스트할 수 없다.
- **Consequences:**
  - 좋은 점: 규칙이 엔티티 한 곳에 있고, 시간을 인자로 받아 EditMode로 확인한다. 화면은 상태 하나로 그린다.
  - 단점: 피버 시작·끝의 순간을 따로 알 수 없어, 나중에 시작 연출을 붙이려면 화면이 이전 상태를 기억해 비교하거나 이벤트를 더해야 한다.

### ADR-5. 피버 시간과 줄어드는 게이지 (T5)
- **Context:** 피버 중 게이지는 남은 시간에 맞춰 줄어든다(spec-fixed 7장). outgame 규칙은 UI가 `Update`에서 값을 읽지 않고 이벤트를 구독해 갱신하게 한다.
- **이미 정해진 것(ADR-4):** 시간은 엔티티 `Tick(deltaTime)`으로 흐르고, 변경은 `OnFeverChanged`로 알린다.
- **Decision:**
  - `FeverManager.Update`가 `Tick(Time.deltaTime)`을 부른다. 피버 중이면 매 프레임 `OnFeverChanged`를 낸다. 피버가 아니면 `Tick`이 `false`라 이벤트를 내지 않는다.
  - `Time.deltaTime`을 쓰므로 앱이 멈춘 동안은 시간이 흐르지 않는다(spec-fixed 2장).
- **Alternatives:**
  - 화면이 피버 시작을 받아 DOTween으로 10초 동안 `fillAmount`를 줄인다: 이벤트는 적다. 하지만 화면과 규칙의 시간이 따로 흘러, 백그라운드에 다녀오면 둘이 어긋날 수 있다.
  - 화면이 `Update`에서 `GaugeRatio`를 읽는다: 가장 단순하지만 outgame 규칙과 어긋난다.
- **Consequences:**
  - 좋은 점: 화면은 이벤트를 구독만 한다. 게이지와 실제 남은 시간이 항상 같다.
  - 단점: 피버 중 10초 동안 매 프레임 이벤트가 나간다(구독자는 게이지 하나라 부담은 작다). 이 동작은 Unity 생명주기라 EditMode로 확인할 수 없다. Play로 확인한다.

### ADR-6. 기획 값 검사의 위치 (T6)
- **Context:** 피버까지 클릭 수, 피버 시간, 대미지 배율이 잘못되면 게임을 시작할 때 알려야 한다(spec-fixed 3장).
- **Decision:**
  - 기획 값은 `FeverSpecSO`(`4.Domain`)에 `[SerializeField] private`으로 두고 get 프로퍼티로 읽는다: `ClicksToFever`(`int`), `Duration`(`float`, 초), `DamageMultiplier`(`double`).
  - 검사 규칙은 `FeverSpecSO.Validate()`에 둔다. 틀린 곳을 모두 모아 한 예외로 알린다: 클릭 수 1 미만, 시간 0 이하(NaN 포함), 배율 1 미만(NaN 포함).
  - `FeverManager`가 `OnAwake`에서 부른다. 에셋이 연결되지 않았으면 매니저가 예외를 던진다.
- **Alternatives:**
  - 매니저 `OnAwake` 안에 검사를 직접 쓴다: 매니저를 띄워야 확인할 수 있다.
  - `Fever` 생성자에서 검사한다: 엔티티를 만들 때마다 검사하고, 에셋 검사와 엔티티 규칙이 섞인다.
- **Consequences:**
  - 좋은 점: 출석 보상 표(`AttendanceRewardTableSO.Validate`)와 같은 모양이다. `ScriptableObject.CreateInstance`로 만들어 EditMode로 확인한다.
  - 단점: 테스트에서 값을 넣으려면 `SerializedObject`를 써야 한다.

### ADR-7. 파일, 폴더, 이름 구성 (T7)
- **Context:** 피버를 어떤 모양으로 나눌지가 다른 결정의 바탕이 된다. 세 가지 안을 일곱 가지 기준으로 비교했다.

  | 기준 | A. 엔티티형 | B. 값 객체 + 계산 함수형 | C. 매니저 필드형 |
  | --- | --- | --- | --- |
  | 1. 데이터 구조 | `Fever` class가 클릭 수·피버 여부·남은 시간을 든다 | `readonly struct FeverState`, 바뀌면 새 값 | `FeverManager`의 private 필드 |
  | 2. 저장소 변경지점 | 없음(저장 안 함) | 없음 | 없음 |
  | 3. 매니저 변경지점 | 엔티티를 들고 `AddClick`·`Tick` 결과로 이벤트 | 값을 갈아 끼우고 이벤트 | 매니저가 계산과 이벤트를 모두 맡음 |
  | 4. 핵심 동작 | 엔티티 메서드 `AddClick`, `Tick(deltaTime)` | 정적 `FeverRules.AddClick(state, spec)` 등 | 매니저 메서드와 `Update` |
  | 5. 화면 구조 | `IReadOnlyFever`를 받아 그림 | `FeverState`를 받아 그림 | 매니저 프로퍼티를 읽어 그림 |
  | 6. 기존 패턴과의 일관성 | `Upgrade`·`Attendance`와 같음 | 프로젝트에 처음 나오는 모양 | 매니저에 규칙이 들어가 outgame 규칙과 어긋남 |
  | 7. 테스트 용이성 | 좋음(시간을 인자로) | 가장 좋음 | 나쁨(MonoBehaviour를 띄워야 함) |

- **Decision:** **A. 엔티티형**으로 한다(추천대로 정함). 이유: 업그레이드·출석과 같은 모양이라 같은 눈으로 검수할 수 있고, 시간을 인자로 넘겨 EditMode로 규칙을 확인할 수 있다. B의 테스트 이점은 작고 새 모양을 들일 만큼은 아니다.

  | 계층 | 위치 | 파일 |
  | --- | --- | --- |
  | 4. Domain | `Assets/01_Script/Outgame/Fever/4.Domain/` | `Fever.cs`, `IReadOnlyFever.cs`, `FeverSpecSO.cs` |
  | 3. Manager | `Assets/01_Script/Outgame/Fever/3.Manager/` | `FeverManager.cs` (`SingletonBehaviour<FeverManager>`, `OnAwake`) |
  | 1. UI | `Assets/01_Script/UI/Fever/` | `UI_FeverGauge.cs` |
  | 인게임 | `Assets/01_Script/Ingame/Capybara/` | `Capybara.cs` 고침(ADR-2) |
  | 기획 값 | `Assets/07_Data/` | `FeverSpec.asset` |
  | 테스트 | `Assets/01_Script/Tests/Editor/Fever/` | `FeverSpecTests.cs`, `FeverTests.cs` |

  - `2.UseCase`, `5.Repository` 폴더는 만들지 않는다(ADR-1).
- **Alternatives:**
  - **B. 값 객체 + 계산 함수형:** 테스트는 가장 쉽다. 하지만 규칙이 값과 정적 함수 두 곳으로 나뉘고 프로젝트에 처음 나오는 모양이라 고르지 않았다.
  - **C. 매니저 필드형:** 파일이 가장 적다. 하지만 규칙이 Unity 생명주기에 묶여 EditMode로 확인하기 어렵고, "매니저는 상태를 들고 지킨다, 규칙은 Domain"이라는 모양과 어긋나 고르지 않았다.
- **Consequences:**
  - 좋은 점: 업그레이드·출석과 파일이 대응해서 검수하기 쉽다. 규칙은 엔티티에 있어 EditMode로 확인한다.
  - 단점: 매 프레임 이벤트(ADR-5)와 `Capybara`의 순서(ADR-2)는 EditMode로 확인하기 어렵다. Play로 확인한다.

### ADR-8. 피버 게이지 프리팹의 스크립트와 초기 상태 (T8)
- **Context:** `UI_FeverGauge` 프리팹은 스크립트 없이 HUD 아래에 놓여 있다. 화면 스크립트를 어디에 붙이고, 시작 상태를 무엇으로 맞출지 정해야 한다.
- **프리팹을 읽고 확인한 것:**
  - 구조: `UI_FeverGauge` > `Gauge`(`Fill`, `Frame`, `Percent`, `Icon`), `Banner`(`Label`)
  - `Fill`: Image Filled, Horizontal, 왼쪽부터, `fillAmount` 0, 그림 `Main_FeverGaugeFill`
  - `Percent`: TMP 「0%」(`LilitaOne SDF`). `Label`: 「FEVER MODE」
  - `Banner`는 꺼진 채 저장돼 있다. 모든 그림·글자의 Raycast Target이 꺼져 있어 카피바라 누름을 막지 않는다.
  - 저장된 상태가 「피버 아님, 0%」와 같다.
- **Decision:**
  - `UI_FeverGauge` 컴포넌트를 **프리팹 루트**(`UI_FeverGauge`)에 붙인다. 프리팹을 고치는 일은 이것 하나다(Unity 에디터에서).
  - `[SerializeField] private`으로 `Fill`(Image), `Percent`(TMP), `Banner`(GameObject), 평소 그림(`Main_FeverGaugeFill`), 피버 그림(`FeverGaugeFill_Fever`)을 연결한다. 그림은 화면 에셋이라 기획 값 에셋에 넣지 않는다.
  - `Start`에서 `OnFeverChanged`를 구독하고 지금 상태로 한 번 그린다. `OnDestroy`에서 해제한다. 프리팹 저장 상태에 기대지 않고 항상 상태로 덮어 그린다.
  - 그리기: `fillAmount = GaugeRatio`, 그림은 `IsFever`로 고르고, 글자는 피버 중 「MAX!」, 아니면 `GaugeRatio × 100`을 버린 정수와 「%」, 배너는 `IsFever`로 켜고 끈다.
- **Alternatives:**
  - 프리팹 저장 상태(0%, 배너 꺼짐)를 믿고 시작 때 그리지 않는다: 누가 프리팹을 바꾸면 화면이 틀린다.
  - 씬의 프리팹 인스턴스에만 컴포넌트를 붙인다: 프리팹과 씬이 달라져 다른 씬에 놓으면 빠진다.
- **Consequences:**
  - 좋은 점: 화면이 항상 상태대로 그려진다. 그리는 곳이 한 곳이다.
  - 단점: 프리팹에 컴포넌트를 붙이고 다섯 칸을 연결하는 작업을 Unity 에디터에서 해야 한다. 「MAX!」·「%」 글자가 코드에 들어간다(화면 문구라 기획 값 에셋에 넣지 않았다).

## 4. Out of Scope

이번에 만들지 않는 것이다. 맡길 때 요청에 없어도 아래 것은 더하지 않는다.

### 규칙
- 피버가 아닐 때 게이지가 저절로 줄어드는 것. 누르지 않아도 모은 클릭 수는 그대로다.
- 오리 공격으로 게이지 채우기. 손 클릭만 채운다.
- 피버 중 오리 공격 속도 올리기. 피버는 대미지 배율만 바꾼다.
- 업그레이드로 피버 시간·배율·필요 클릭 수 바꾸기. 업그레이드는 5종 그대로다.
- 피버를 연달아 쌓기(피버 중 다시 모아 시간 늘리기). 피버 중에는 게이지가 차지 않는다.

### 저장
- 피버 상태와 모은 클릭 수 저장. 들어올 때마다 0부터다(spec-fixed 4장).

### 화면과 연출
- 배너·게이지의 등장/퇴장 애니메이션(DOTween 펀치, 깜박임 등). 배너는 켜고 끄기만 한다(ADR-4 단점 참고).
- 피버 시작 효과음, 피버 중 BGM 바꾸기. `Click.wav`, `Capybara_Hot_Spring.mp3`가 있어도 쓰지 않는다.
- 피버 시작 때 기존 Feedback(`CameraShakeFeedback`, `FlashFeedback`, `ScaleFeedback`)으로 연출 더하기.
- 피버 중 대미지 숫자 색 바꾸기. `DamageFloater`의 손 클릭·오리 색은 그대로 쓴다.
- 피버 중 카피바라·오리 애니메이션 바꾸기. `Assets/04_Animation`은 요청 없이 고치지 않는다.
- 남은 시간을 초 단위 글자로 보여 주기. 피버 중 글자는 「MAX!」다.
- 게이지가 찰 때 트윈으로 부드럽게 차기. 손 클릭마다 바로 그린다(줄어들 때만 매 프레임).
- `Icon`(`UI_ic_fever`), `Frame` 그림 바꾸기. 프리팹 그대로 둔다.
- 피버 게이지 프리팹의 배치·글꼴 수정. 컴포넌트를 붙이는 일만 한다(ADR-8).

### 다른 기능 범위
- 피버 횟수나 피버로 번 골드 같은 통계(통계 화면은 CLAUDE.md 범위 밖)
- 광고 보고 피버 바로 켜기(광고는 CLAUDE.md 범위 밖)
- 동료가 피버에 주는 효과(동료는 CLAUDE.md 범위 밖)
- 피버 값을 바꿔 보는 디버그 도구(치트 버튼, 에디터 메뉴). 확인 방법은 6장을 따른다.

## 5. 용어 정의

| 기획에서 쓰는 말 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 피버 / 피버 모드 | `Fever` | 게이지가 가득 차면 잠깐 대미지가 두 배가 되는 상태 |
| 손 클릭 | `ClickType.Manual` | 플레이어가 카피바라를 손으로 눌러 친 것 |
| 오리 공격 | `ClickType.Auto` (`AutoClicker`) | 오리가 일정 간격으로 카피바라를 자동으로 친 것 |
| 치기 | `Capybara.Hit(ClickInfo)` | 손 클릭과 오리 공격이 모두 들어가는 한 곳 |
| 피버 게이지 | Gauge | 손 클릭으로 차고, 피버 중에는 남은 시간을 보여 주는 막대 |
| 모은 클릭 수 | `ClickCount` | 피버가 아닐 때 게이지에 모은 손 클릭 수(0~30) |
| 피버 중인지 | `IsFever` | 지금 피버 모드인지 |
| 피버까지 클릭 수 | `ClicksToFever` | 게이지를 가득 채우는 손 클릭 수(기획 값 30) |
| 피버 시간 | `Duration` | 피버가 이어지는 시간(기획 값 10초) |
| 남은 시간 | `RemainingTime` | 피버가 끝날 때까지 남은 시간(초) |
| 대미지 배율 | `DamageMultiplier` | 피버 중 대미지에 곱하는 값(기획 값 2). 피버가 아니면 1 |
| 게이지 비율 | `GaugeRatio` | 게이지가 찬 정도(0~1). 피버가 아니면 모은 클릭 수 ÷ 30, 피버 중이면 남은 시간 ÷ 10초 |
| 피버 기획 값 | `FeverSpecSO` (`FeverSpec.asset`) | 피버까지 클릭 수, 피버 시간, 대미지 배율을 담은 기획 값 |
| 피버 게이지 화면 | `UI_FeverGauge` | HUD 아래에 놓은 게이지·배너 프리팹과 그 화면 스크립트 |
| 배너 | `Banner` | 피버 중에만 보이는 「FEVER MODE」 글자 |

- spec-fixed 0장 표에 `IsFever`를 더하고, 피버 기획 값의 코드 이름을 `FeverSpecSO`로 정했다(ADR-3, ADR-6).

## 6. 확인 방법

- **EditMode 테스트:**
  - 엔티티 `Fever`의 규칙(ADR-4): 클릭 모으기, 피버 시작, 피버 중 클릭 무시, 시간 흐름, 피버 끝, 배율, 게이지 비율. 시간은 `Tick`의 인자로 넘긴다.
  - 기획 값 검사 `FeverSpecSO.Validate()`(ADR-6). 테스트용 에셋은 `ScriptableObject.CreateInstance`와 `SerializedObject`로 만든다.
- **Play로 확인:** EditMode로 확인할 수 없는 것이다.
  - `Capybara.Hit`의 순서: 30번째 클릭은 평소 대미지, 그다음부터 두 배(ADR-2)
  - 오리 공격 두 배와 게이지가 차지 않음(ADR-2)
  - 매 프레임 줄어드는 게이지와 피버 끝(ADR-5)
  - 게이지 그림·글자·배너 화면(ADR-8)
- **대미지 확인 방법:** 업그레이드를 사지 않은 계정은 클릭 파워와 자동 파워가 모두 1이다. 평소 대미지 숫자는 「1」, 피버 중에는 「2」가 떠야 하고, HUD 골드도 그만큼 는다. 업그레이드를 산 계정이면 업그레이드 화면의 파워 값의 두 배인지 본다.
- **값 바꾸기:** 디버그 도구는 넣지 않는다(4장). 기획 값 그대로(30번, 10초) 확인한다. 30번은 금방 누를 수 있고 10초는 기다릴 수 있다. 기획 값 검사를 확인할 때만 `FeverSpec.asset`의 값을 Inspector에서 잠깐 바꾸고, 확인이 끝나면 30 · 10 · 2로 되돌린다.
