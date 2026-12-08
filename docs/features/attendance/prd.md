# 출석체크 PRD

- 기준 문서: `spec-original.md`(기능 정의서), `spec-fixed.md`(확정 스펙)
- 상태: 3장 기술 결정 ADR-1~ADR-8을 모두 정했다(엔티티형 구조 선택, 2026-12-08). 4장 Out of Scope를 확정했다. 만들면서 문제가 드러나면 해당 부분을 고친다.

> **정의서와 다르면 이 문서를 따른다.** `spec-original.md`와 `spec-fixed.md`는 고치지 않는다. 확정 스펙과 다르거나 더 구체적으로 정한 곳은 아래와 같다.
> - spec-fixed 「기술 결정 TODO」 T1~T8 → 3장 ADR-1~ADR-8로 모두 정했다.
> - 연출 오브젝트: spec-fixed 8장에는 `FxRays` · `FxGlow` · `Confetti`만 적혀 있다. 프리팹에는 `FxSparkle`도 있어서 네 개 모두를 연출에 쓰고, 창을 열 때 네 개 모두 끈다(ADR-7).
> - 다시 판정하는 때(spec-fixed 7장): 앱 복귀는 매니저가 감지하고, 창을 열 때는 창이 매니저에서 직접 읽어 그린다(ADR-5).
> - 시계 조작 방어(spec-fixed 7장 「이번에 넣지 않는 것」): 날짜만 서버가 판정해서는 풀리지 않는다. 출석 기록도 서버로 옮겨야 한다(4장, ADR-1 · 8).
> - 깨진 저장값(spec-fixed 9장): 기본값으로 되돌릴 때 Console 경고 로그 한 줄을 남긴다. 플레이어에게 보이는 안내는 없다(ADR-8).
> - 수령 순서(spec-fixed 6장): 보상을 읽어 둔 뒤 기록하고 지급하는 순서는 매니저 두 개를 엮는 일이라 EditMode 테스트로 확인하지 않는다. **Play로 확인**한다. 3일차를 받으면 4일차 보상(젬 50)이 아니라 골드 1,000,000이 나가는지 본다(6장, ADR-4, `issues.md` 이슈 3).

## 1. 개요

### 목적
플레이어가 하루에 한 번 게임에 들어와 보상을 받게 해서, 매일 접속할 이유를 만든다.

### 무엇을 만드나
- 7칸짜리 출석 창(`UI_AttendancePopup`)과 HUD 출석 버튼(`AttendanceButton`), 빨간 점(`RedDot`)
- 하루에 한 칸씩 보상을 받는 누적 출석. 7일이 한 바퀴다.
- 계정(이메일)마다 PlayerPrefs에 저장하는 출석 기록

### 핵심 규칙 요약 (자세한 것은 `spec-fixed.md`)

| 항목 | 규칙 | spec-fixed |
| --- | --- | --- |
| 출석 | 누적. 빠진 날이 있어도 1일차로 돌아가지 않는다. 7일차를 받은 다음 출석은 1일차부터 | 1장 |
| 날짜 | 기기 시계의 날짜, 로컬 자정에 바뀜. 시계 조작은 이번에 막지 않음 | 2장 |
| 보상 | 젬 10 · 젬 20 · 골드 1,000,000 · 젬 50 · 젬 100 · 젬 500 · 젬 1,000. 데이터 에셋에 둠 | 3장 |
| 저장 | `ClaimedCount`, `LastClaimDate`를 계정마다 PlayerPrefs에 저장 | 4장 |
| 받을 수 있나 | 한 번도 안 받았거나, 오늘이 `LastClaimDate`와 다른 날 | 5장 |
| 수령 순서 | 확인 → 보상 읽어 두기 → 기록·저장 → 지급 | 6장 |
| 화면 | 받을 게 있으면 자동으로 열림, 버튼으로도 열림. 받은 뒤에도 창은 열린 채 남음 | 7장 |
| 연출 | DOTween 트윈 | 8장 |

## 2. 사용자 스토리

- **US-1.** 플레이어로서, HUD의 출석 버튼을 눌러 출석 창을 열고 싶다. 1일차부터 7일차까지 받을 보상을 미리 볼 수 있게.
- **US-2.** 플레이어로서, 오늘 받을 보상이 있을 때 출석 버튼의 빨간 점으로 알고 싶다. 받는 것을 잊지 않게.
- **US-3.** 플레이어로서, 받을 보상이 있는 날 게임에 들어오면 출석 창이 저절로 열리면 좋겠다. 따로 찾지 않아도 되게.
- **US-4.** 플레이어로서, 오늘 받을 칸에서 「보상 수령」을 눌러 그 칸의 골드나 젬을 받고 싶다. 받은 재화로 업그레이드를 살 수 있게.
- **US-5.** 플레이어로서, 받은 칸에는 체크가 보이고, 오늘 이미 받았으면 그렇다는 안내를 보고 싶다. 내가 어디까지 받았는지 알 수 있게.
- **US-6.** 플레이어로서, 며칠 빠져도 진행이 초기화되지 않으면 좋겠다. 쉬었다 와도 이어서 받을 수 있게.
- **US-7.** 플레이어로서, 7일차를 받은 다음 출석하면 1일차부터 다시 받고 싶다. 매주 계속 받을 수 있게.
- **US-8.** 플레이어로서, 게임을 껐다 켠 뒤 다시 로그인해도 내 출석 기록이 계정마다 따로 그대로 남으면 좋겠다. 같은 기기에서 다른 계정으로 로그인하면 그 계정의 기록이 보여야 한다. 게임 안에서 계정을 바꾸는 흐름은 4장에 따라 만들지 않는다.

## 3. 기술 결정

`spec-fixed.md`의 「기술 결정 TODO」 T1~T8을 ADR-1~ADR-8로 옮겼다. 결정마다 아래 네 요소로 적는다.

| 요소 | 적는 것 |
| --- | --- |
| Context | 왜 이 결정이 필요한가 |
| Decision | 무엇으로 정했나 |
| Alternatives | 고르지 않은 안과 고르지 않은 이유 |
| Consequences | 좋은 점과 단점 |

### ADR-1. 오늘 날짜를 알려 주는 코드의 위치와 만드는 주체 (T1)
- **Context:** 판단 규칙이 기기 시계를 직접 읽으면 날짜를 바꿔 가며 테스트할 수 없다. 나중에 서버가 날짜를 판정하게 바꿀 때도 갈아 끼울 자리가 필요하다.
- **이미 정해진 것(ADR-4·6):**
  - 오늘 날짜는 약속 `IDateProvider`(4.Domain)로 받는다.
  - 매니저가 `IDateProvider`에 물어 엔티티 메서드에 인자로 넘긴다.
- **Decision:**
  - 기기 시계를 읽는 `DeviceDateProvider`(`DateTime.Now.Date`를 돌려줌)를 `IDateProvider` 옆 `4.Domain`에 둔다.
  - `AttendanceManager`가 Awake 때 `new`로 만든다. 프로젝트 규칙에 따라 `SingletonBehaviour`의 `Awake`가 부르는 `OnAwake`에 쓴다. 저장소를 만드는 방식과 같다.
  - 이유: 기기 시계를 읽는 짧은 코드라 규칙 문서에 예외를 더할 일이 아니다.
  - 테스트는 매니저를 거치지 않고 엔티티 메서드에 날짜를 바로 넘기므로, 테스트용 날짜 구현은 만들지 않는다.
- **Alternatives:**
  - `5.Repository`에 둔다: outgame 규칙은 Repository를 "저장소 약속의 구현" 자리로 적는다. 날짜를 읽는 구현은 저장소가 아니어서 규칙에 예외를 더해야 한다.
  - 매니저가 `DateTime.Now`를 바로 읽는다: 서버로 바꿀 때 갈아 끼울 자리가 없다.
- **Consequences:**
  - 좋은 점: 기기 시계를 읽는 짧은 코드라 규칙 문서에 예외를 더하지 않아도 된다. 날짜 출처를 바꿀 자리가 하나로 모인다.
  - 단점: 서버가 날짜를 판정하도록 바꾸면 서버를 부르는 구현은 Domain에 둘 수 없다. 그때 구현의 계층을 다시 정해야 한다.

### ADR-2. 보상 표 검사의 위치 (T2)
- **Context:** 보상 표가 7줄이 아니거나, 금액이 0 이하이거나, 재화 종류가 틀리면 게임을 시작할 때 알려야 한다(spec-fixed 3장).
- **Decision:**
  - 검사 규칙은 `AttendanceRewardTableSO`의 메서드(예: `Validate()`)에 둔다. 틀린 곳을 모두 모아 한 번에 예외로 알린다: 7줄이 아님, 금액이 0 이하, 정의되지 않은 재화 종류.
  - `AttendanceManager`가 `OnAwake`에서 이 메서드를 부른다. 테이블이 연결되지 않았으면 매니저가 예외를 던진다(`UpgradeManager`와 같다).
- **Alternatives:**
  - 매니저 `OnAwake` 안에 검사를 직접 쓴다(업그레이드 방식): 검사 규칙을 확인하려면 매니저를 띄워야 해서 EditMode로 테스트하기 어렵다.
  - 보상 한 줄(`AttendanceReward`)의 생성자에서 검사한다: Inspector가 직렬화로 값을 넣으므로 생성자가 불리지 않는다.
- **Consequences:**
  - 좋은 점: `ScriptableObject.CreateInstance`로 테이블을 만들어 검사 규칙을 EditMode로 확인할 수 있다. 검사 자리가 테이블 한 곳이다.
  - 단점: 업그레이드(매니저에서 검사)와 모양이 한 군데 다르다. 테스트에서 테이블에 값을 넣으려면 `SerializedObject`를 쓰거나 테스트용 설정 메서드가 필요하다.

### ADR-3. 출석 상태의 모양 (T3)
- **Context:** 출석 상태(받은 칸 수, 마지막 수령 날짜)를 어떤 모양으로 들지에 따라 저장소, 매니저, 테스트의 모양이 모두 따라간다.
- **Decision:** 엔티티 `Attendance`(class)로 든다.
  - `ClaimedCount`: `int`, 0~7
  - `LastClaimDate`: `DateTime?`. 날짜만 쓰고, `null`이면 한 번도 안 받은 것이다.
  - 생성자에서 `ClaimedCount`가 0~7인지 검사하고, `LastClaimDate`는 날짜 부분만 남긴다.
  - 상태는 자기 메서드(ADR-4의 `TryClaim`)로만 바꾼다.
  - 매니저 밖으로는 읽기 전용 인터페이스 `IReadOnlyAttendance`로만 내보낸다.
- **Alternatives:**
  - 바뀌지 않는 값 객체 `readonly struct AttendanceRecord`: 수령하면 새 값을 돌려준다. 값 비교로 테스트하기 가장 쉽다. 하지만 규칙을 둘 정적 함수 모양이 프로젝트에 처음 나오고, 상태와 규칙이 두 곳으로 나뉜다.
  - 서비스 안에 숨긴 상태: 상태를 밖에서 만들 수 없어 규칙만 따로 테스트하기 어렵다.
- **Consequences:**
  - 좋은 점: `Upgrade` / `IReadOnlyUpgrade`와 같은 모양이라 읽고 검수하기 쉽다. 잘못된 상태(칸 수 8, 음수)는 만들 때 막힌다.
  - 단점: 엔티티는 바뀌는 객체라, 매니저 밖으로 원본이 새면 아무나 상태를 바꿀 수 있다. 읽기 전용 인터페이스로 막지만 형변환까지 막지는 못한다.

### ADR-4. 판단 규칙의 계산 주체와 매니저 이벤트 (T4)
- **Context:** 받을 수 있는지, 오늘 받을 칸, 칸 상태(Done / Ready / Wait), 수령을 누가 계산하는지 정해야 한다. 매니저가 무엇을 알릴지도 정해야 한다.
- **Decision:**
  - **엔티티 `Attendance`가 규칙을 계산한다.** 오늘 날짜는 인자로 받는다.
    - `bool CanClaim(DateTime today)`: 한 번도 안 받았거나, 오늘이 `LastClaimDate`와 다른 날이면 `true`
    - `int GetTodayDay()`: `ClaimedCount`가 7이면 1, 아니면 `ClaimedCount + 1`
    - `SlotState GetSlotState(int day, DateTime today)`: spec-fixed 5장의 칸 상태
    - `bool TryClaim(DateTime today)`: 받을 수 없으면 `false`. 받으면 `ClaimedCount`와 `LastClaimDate`를 바꾼다(`Upgrade.TryLevelUp`과 같은 모양).
  - **보상은 엔티티가 모른다.** 매니저가 보상 표에서 `GetTodayDay()`번째 줄을 읽어 `Currency`로 돌려준다.
  - **`AttendanceManager`의 공개 동작:**
    - 읽기: `Get()`(→ `IReadOnlyAttendance`), `CanClaim`, `GetTodayReward()`, `GetSlotState(int day)`, `GetReward(int day)`
    - 바꾸기: `TryClaim()`
    - 화면이 날짜를 몰라도 되도록, 날짜가 필요한 메서드는 매니저가 `IDateProvider`의 오늘 날짜를 채워 부른다.
  - **이벤트:** `event Action<IReadOnlyAttendance> OnAttendanceChanged`. `TryClaim()`이 성공해 저장한 뒤에 낸다. 다시 판정할 때(ADR-5)에도 같은 이벤트를 쓴다.
  - **수령 유스케이스 `ClaimAttendanceUseCase`:**
    - `CanExecute()`: `AttendanceManager.CanClaim`만 묻는다.
    - `Execute()`: 아래 순서로 처리한다(spec-fixed 6장).
      1. `CanExecute`를 확인한다.
      2. `GetTodayReward()`로 보상을 읽어 둔다.
      3. `TryClaim()`으로 기록하고 저장한다.
      4. `CurrencyManager.Add(보상)`으로 지급한다.
- **Alternatives:**
  - 정적 함수(`AttendanceRules`)가 계산: 상태를 준비하지 않아도 테스트할 수 있다. 하지만 업그레이드와 모양이 달라진다.
  - 매니저가 직접 계산: 매니저 없이 테스트할 수 없고, 규칙이 Unity 생명주기에 묶인다.
- **Consequences:**
  - 좋은 점: 규칙이 모두 엔티티에 있고 날짜를 인자로 받으므로, `new Attendance(3, 12/10)`처럼 만들어 EditMode로 확인할 수 있다. 수령 순서는 유스케이스 한 곳에 있다.
  - 단점: 매니저에 날짜를 채워 주는 얇은 메서드가 여럿 생긴다. 보상을 읽는 일과 기록하는 일이 다른 호출이라, 유스케이스가 순서를 어기면 다음 칸 보상이 나간다. 이 순서는 매니저 두 개를 엮는 일이라 EditMode로 확인하기 어렵다.
  - 서버 전환: 서버가 날짜를 판정하게 바꾸면 `IDateProvider` 구현을 바꾼다. 수령 유스케이스는 서버 응답을 기다리게 고친다. 어느 구조를 골라도 고쳐야 하는 부분이다. 시계 조작까지 막으려면 출석 기록 저장(ADR-8)도 서버로 옮겨야 한다. 날짜 구현만 바꾸면 PlayerPrefs의 기록을 고쳐 다시 받을 수 있다.

### ADR-5. 앱 복귀와 날짜 바뀜 감지 (T5)
- **Context:** 자정을 실시간으로 감시하지 않는다. 대신 창을 열 때, 앱이 복귀할 때, 「보상 수령」을 누를 때 다시 판정하고, 그 결과로 빨간 점과 출석 창을 다시 그린다(spec-fixed 7장).
- **이미 정해진 것(ADR-4):** 다시 판정한 결과는 매니저의 `OnAttendanceChanged`로 알린다.
- **Decision:**
  - **앱 복귀:** `AttendanceManager`가 `OnApplicationFocus(true)`로 감지해 `OnAttendanceChanged`를 한 번 낸다. 날짜가 바뀌었는지는 따지지 않고 낸다. 화면이 받아 다시 그리면 같은 날이라도 결과가 같으므로 문제가 없다.
  - **창 열기:** 이벤트를 기다리지 않는다. 출석 창이 켜질 때(`OnEnable`) 매니저에서 직접 읽어 그린다.
  - **「보상 수령」:** 누르는 순간 유스케이스의 `CanExecute`가 오늘 날짜로 다시 판정한다.
- **Alternatives:**
  - 화면마다 `OnApplicationFocus`를 감지한다: 빨간 점과 출석 창이 서로 다른 때에 바뀌고, 같은 코드가 두 곳에 생긴다.
  - 매니저가 마지막 판정 결과를 기억했다가 바뀌었을 때만 낸다: 이벤트는 줄지만, 비교할 상태를 하나 더 들어야 한다.
- **Consequences:**
  - 좋은 점: 감지가 한 곳이라 빨간 점과 출석 창이 같은 때에 바뀐다. 화면은 이벤트를 구독만 한다(outgame 규칙).
  - 단점: 이 동작은 매니저의 Unity 생명주기라 EditMode 테스트로 확인할 수 없다. Play에서 기기 날짜를 바꿔 확인한다. 날짜가 그대로여도 포커스가 돌아올 때마다 다시 그린다.

### ADR-6. 파일, 폴더, 이름 구성 (T6)
- **Context:** 출석은 상태, 규칙, 저장, 이벤트, 수령, 화면 둘에 걸쳐 있다. 이것을 어떤 모양으로 나눌지가 다른 결정의 바탕이 된다. 세 가지 안을 일곱 가지 기준으로 비교했다: 데이터 구조, 저장소 변경지점, 매니저 변경지점, 핵심 동작, 화면 구조, 기존 패턴과의 일관성, 테스트 용이성.
- **Decision:** **엔티티형**으로 한다. 업그레이드(`Upgrade` / `IReadOnlyUpgrade` / `UpgradeManager` / `PurchaseUpgradeUseCase`)와 같은 모양이다.
  - `Attendance` 엔티티가 받은 칸 수와 마지막 수령 날짜를 든다. 규칙 메서드는 오늘 날짜를 인자로 받는다.
  - 오늘 날짜는 매니저가 `IDateProvider`에 물어서 넘긴다.
  - **고른 이유:**
    1. 업그레이드를 엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스로 만들어 봤다. 같은 모양이어야 받은 코드를 읽고 검수할 수 있다.
    2. 나중에 서버가 날짜를 판정하게 바꿀 때는 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 바꾼다. 그래서 서버 전환은 이번 선택의 기준이 아니다.
    3. 앱이 복귀할 때 이벤트를 한 번 내는 것은 EditMode 테스트가 아니라 Play로 확인한다. 그래서 테스트 용이성에서 값 객체형이 조금 앞서는 것도 결정적이지 않다.

  파일 구성은 아래와 같다.

  | 계층 | 위치 | 파일 |
  | --- | --- | --- |
  | 4. Domain | `Assets/01_Script/Outgame/Attendance/4.Domain/` | `Attendance.cs`, `IReadOnlyAttendance.cs`, `SlotState.cs`(Done / Ready / Wait), `AttendanceReward.cs`(보상 한 줄), `AttendanceRewardTableSO.cs`, `IAttendanceRepository.cs`, `IDateProvider.cs` |
  | 5. Repository | `Assets/01_Script/Outgame/Attendance/5.Repository/` | `PlayerPrefsAttendanceRepository.cs` |
  | 3. Manager | `Assets/01_Script/Outgame/Attendance/3.Manager/` | `AttendanceManager.cs` (`SingletonBehaviour<AttendanceManager>`, `OnAwake`) |
  | 2. UseCase | `Assets/01_Script/Outgame/Attendance/2.UseCase/` | `ClaimAttendanceUseCase.cs` |
  | 1. UI | `Assets/01_Script/UI/Attendance/` | `UI_AttendancePopup.cs`(7칸, 문구, 「보상 수령」, 닫기, 연출), `UI_AttendanceSlot.cs`(칸 하나), `UI_AttendanceButton.cs`(빨간 점, 창 열기, 자동 열기) |
  | 기획 값 | `Assets/07_Data/` | `AttendanceRewardTable.asset` |
  | 테스트 | `Assets/01_Script/Tests/Editor/Attendance/` | `AttendanceTests.cs` |

  - `DeviceDateProvider.cs`도 `4.Domain`에 둔다(ADR-1).
  - 칸 그리기는 `UI_AttendanceSlot`이 맡는다(ADR-7).
- **Alternatives:**
  - **값 객체 + 계산 함수형**: `readonly struct AttendanceRecord`와 정적 `AttendanceRules`로 만든다. 테스트는 가장 쉽다. 하지만 규칙을 정적 함수로 빼는 모양이 프로젝트에 처음이고, 규칙이 기록과 함수 두 곳으로 나뉜다. 업그레이드를 읽던 방식으로 검수하기 어려워 고르지 않았다.
  - **서비스형**: `IAttendanceService` / `LocalAttendanceService`(계정의 `IAuthService`와 같은 모양)가 판정, 수령, 저장을 모두 맡는다. 서버로 옮기기는 가장 쉽다. 하지만 규칙과 PlayerPrefs가 한 클래스에 섞여 EditMode 테스트가 어렵고, "Repository는 저장만 한다"는 규칙과 어긋난다. 서버로 옮길 때는 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 고쳐야 하므로, 이 장점은 크지 않아 고르지 않았다.
- **Consequences:**
  - 좋은 점: 업그레이드와 파일이 1:1로 대응해서 받은 코드를 같은 눈으로 검수할 수 있다. 규칙은 엔티티에 있어 EditMode로 확인한다.
  - 단점: 앱이 복귀할 때 이벤트를 한 번 내는 일은 매니저 안의 동작이라 EditMode 테스트로 확인하기 어렵다. Play로 확인한다. 엔티티가 바뀌는 객체라는 위험은 ADR-3에 적었다.

### ADR-7. 출석 창 프리팹의 초기 상태 처리 (T7)
- **Context:** 출석 창 프리팹에는 미리 켜 둔 오브젝트가 있다. `Slot1`에는 `Check`가, `Slot2`에는 `Highlight`가 켜져 있고, 연출 오브젝트도 있다. 칸 글자에는 임시 보상이 적혀 있다. 코드가 시작할 때 이것을 실제 상태로 맞춰야 한다.
- **프리팹을 읽고 확인한 것:**
  - 칸 7개(`Slot1`~`Slot7`)의 구성이 같다: `Day`, `Amount`, `Coin`, `Check`, `Highlight` 등.
  - `Check`는 `Slot1`에서만, `Highlight`는 `Slot2`에서만 켜져 있다.
  - 수령 연출 네 개(`FxGlow`, `FxRays`, `FxSparkle`, `Confetti`)가 모두 켜진 채 저장돼 있다.
- **Decision:**
  - **프리팹 파일은 고치지 않는다.** 코드가 그릴 때마다 실제 상태로 덮어쓴다.
  - **칸 하나를 그리는 `UI_AttendanceSlot` 컴포넌트를 둔다.**
    - 칸마다 붙이고, `Day` · `Amount` 글자, `Coin` 아이콘, `Check`, `Highlight`를 `[SerializeField]`로 든다.
    - `UI_UpgradeItem`처럼 칸 하나가 자기 오브젝트를 안다.
    - `UI_AttendancePopup`은 칸 7개를 배열로 들고, 칸마다 보상과 `SlotState`를 넘긴다.
  - **창이 켜질 때(`OnEnable`) 할 일:**
    - 수령 연출 네 개를 끈다.
    - 7칸을 매니저의 상태로 그린다.
    - `Check`와 `Highlight`는 상태에 맞춰 켜고 끈다: Done이면 `Check`, Ready이면 `Highlight`.
  - **연출:** 수령에 성공했을 때만 연출을 켜고 DOTween으로 재생한다. 창이 꺼질 때 트윈을 `Kill`하고 연출을 끈다.
- **Alternatives:**
  - 프리팹에서 연출과 칸 상태를 꺼 두도록 고친다: 프리팹 상태에 기대게 되고, 누가 다시 켜 두면 화면이 틀린다.
  - 창 스크립트가 칸 7개의 자식을 모두 `[SerializeField]` 배열로 직접 든다: 배열이 다섯 개 넘게 생기고, 칸과 배열 순서가 어긋나기 쉽다.
- **Consequences:**
  - 좋은 점: 프리팹에 무엇이 켜져 있든 화면은 항상 상태대로 그려진다. 칸 그리기가 한 곳에 모인다.
  - 단점: 칸 7개에 컴포넌트를 붙이고 연결하는 작업을 Unity 에디터에서 해야 한다. 프리팹의 임시 글자(「+5 젬」 등)와 미리 켜 둔 상태는 Play 전 에디터 화면에 그대로 보인다. 프리팹을 고쳐 맞추는 일은 4장에 따라 이번에 하지 않는다.

### ADR-8. 저장 형태 (T8)
- **Context:** 출석 기록을 계정(이메일)마다 PlayerPrefs에 저장한다(spec-fixed 4장). 엔티티형에서는 저장소가 엔티티를 읽고 쓴다.
- **Decision:** 값마다 키 하나로 저장한다. `add-repository` Skill을 따른다.
  - **약속:** `IAttendanceRepository { Attendance Load(); void Save(IReadOnlyAttendance attendance); }`
  - **구현 `PlayerPrefsAttendanceRepository(email)`:**
    - `{email}_Attendance_ClaimedCount`: `int`
    - `{email}_Attendance_LastClaimDate`: `yyyy-MM-dd` 문자열(InvariantCulture). 한 번도 안 받았으면 키를 두지 않는다.
  - **저장:** 두 값을 `Set`한 뒤 `PlayerPrefs.Save()`를 한 번 부른다.
  - **불러오기:** 값이 없으면 `new Attendance(0, null)`을 돌려준다. 값이 있는데 읽을 수 없거나 칸 수가 0~7 밖이면, 기본값으로 되돌리면서 `Debug.LogWarning`으로 경고 로그 **한 줄**을 남긴다. 플레이어에게 보이는 안내 화면은 넣지 않는다.
  - **만드는 곳:** 매니저가 `OnAwake`에서 로그인한 이메일로 만든다. 업그레이드 저장소와 같다.
- **Alternatives:**
  - 두 값을 한 문자열(JSON)로 묶기: 두 값을 함께 쓰는 장점이 있다. 하지만 재화·업그레이드 저장소와 모양이 다르다. `JsonUtility`는 `DateTime?`을 직렬화하지 못해 따로 변환 코드가 필요하다.
- **Consequences:**
  - 좋은 점: 재화·업그레이드 저장소와 같은 모양이라 검수하기 쉽다. 기록이 조용히 1일차로 돌아가도 Console 경고로 이유를 알 수 있다.
  - 단점: 로컬 저장이라 PlayerPrefs를 고치면 기록을 바꿀 수 있다. 시계 조작 방어와 함께 서버로 옮길 때 푼다(4장). 키가 둘이라, 한쪽 키만 지워지거나 깨지면 두 값이 서로 맞지 않을 수 있다. 예를 들어 날짜는 있는데 칸 수가 0이면 그날은 받을 수 없고 다음 날 1일차부터 받는다. 이 경우를 따로 막지는 않는다.

## 4. Out of Scope

이번에 만들지 않는 것이다. 맡길 때 요청에 없어도 아래 것은 더하지 않는다.

### 서버와 보안
- **시계 조작 방어, 서버 저장, 서버 날짜 판정.** 날짜 판정과 출석 기록을 모두 서버로 옮길 때 함께 푼다. 날짜만 서버로 옮기면 로컬 기록을 고쳐 다시 받을 수 있어서 둘 다 옮겨야 한다(ADR-1 · 8의 단점).

### 규칙
- 바퀴마다 보상 키우기. 보상은 바퀴마다 같다.
- 연속 출석 보너스. 출석은 누적 규칙 하나만 쓴다.
- 놓친 날 보상 몰아 받기(「모두 받기」). 하루에 한 칸만 받는다. `Attend_BtnClaimAll` 스프라이트가 있어도 쓰지 않는다.

### 화면과 연출
- 실시간 감시가 필요한 것: 자정 실시간 감시, 다음 출석까지 남은 시간 표시. 다시 판정하는 때는 ADR-5의 세 때뿐이다.
- 수령한 뒤 출석 창 자동으로 닫기. 창은 열린 채 남는다.
- 출석 창 열기·닫기 애니메이션. 연출은 ADR-7의 수령 연출만 쓴다.
- 보상 아이콘이 HUD 재화 쪽으로 날아가는 연출
- 7일차 칸 특별 강조(`Attend_Day7Panel` 등). 프리팹에 있는 그대로 둔다.
- 수령 효과음
- 출석 창 프리팹 수정. 임시 글자와 미리 켜 둔 상태는 코드가 덮어 그린다(ADR-7).
- 깨진 저장값을 알리는 안내 화면. Console 경고 로그 한 줄만 남긴다(ADR-8).

### 다른 기능 범위
- 누적 출석 일수나 바퀴 수 표시(통계 화면은 CLAUDE.md 범위 밖)
- 출석 알림(로컬 알림, 푸시)
- 광고 보고 보상 2배(광고는 CLAUDE.md 범위 밖)
- 로그아웃과 게임 안에서 계정 바꾸기 흐름. 지금 로그아웃 화면이 없다.
- 날짜를 옮겨 보는 디버그 도구(에디터 메뉴, 치트 버튼). 확인 방법은 6장을 따른다.

## 5. 용어 정의

| 기획에서 쓰는 말 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 출석 | `Attendance` | 하루에 한 번 칸 하나의 보상을 받는 기능 |
| 칸 / N일차 | Slot, Day | 출석 창의 1~7번 칸 |
| 바퀴 | Cycle | 1일차부터 7일차까지 한 번 도는 것 |
| 받은 칸 수 | `ClaimedCount` | 이번 바퀴에서 받은 칸 수(0~7) |
| 마지막 수령 날짜 | `LastClaimDate` | 마지막으로 보상을 받은 날짜 |
| 오늘 받을 칸 | Today slot | 오늘 받으면 열리는 칸 |
| 보상 수령 | Claim | 오늘 받을 칸의 보상을 받는 일 |
| 보상 표 | Reward table | 칸마다 재화 종류와 금액을 적은 기획 값 |
| 칸 상태 | Done / Ready / Wait | 받은 칸 / 오늘 받을 칸 / 아직 날이 오지 않은 칸 |
| 출석 창 | `UI_AttendancePopup` | 7칸과 「보상 수령」 버튼이 있는 팝업 |
| 출석 버튼 | `AttendanceButton` | HUD 오른쪽 위의 달력 아이콘. 출석 창을 연다 |
| 빨간 점 | `RedDot` | 출석 버튼 위의 표시. 오늘 받을 보상이 있음을 알린다 |

## 6. 확인 방법

- **EditMode 테스트:** 엔티티 `Attendance`의 규칙(ADR-4)과 보상 표 검사(ADR-2)를 확인한다. 날짜는 메서드 인자로 넘긴다.
- **Play로 확인:** EditMode로 확인할 수 없는 것이다.
  - 앱 복귀 때 이벤트 한 번(ADR-5)
  - 수령 순서(ADR-4)
  - 칸·문구·빨간 점 화면, 연출(ADR-7)
- **날짜 바꾸기:** 날짜를 옮겨 보는 디버그 도구는 넣지 않는다(4장). Play 중에 **기기(Windows) 날짜를 바꿔** 확인한다. 예를 들어 날짜를 하루 뒤로 바꾼 뒤 Game 창을 다시 눌러 포커스를 돌려주면, 빨간 점이 켜지고 출석 창이 다음 칸을 Ready로 그려야 한다. 확인이 끝나면 기기 날짜를 자동 설정으로 되돌린다.
