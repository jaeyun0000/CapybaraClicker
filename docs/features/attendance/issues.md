# 출석체크 이슈 목록

- 기준 문서: `prd.md`(정의서와 다르면 PRD를 따른다), `spec-fixed.md`
- **나누는 원칙:** 수직 슬라이스로 나눈다. 이슈 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있어야 한다.
- **완료 조건:** Given-When-Then으로 적고, 두 묶음으로 나눈다.
  - **EditMode 테스트:** 다음 단계(TDD)에서 실패하는 테스트로 먼저 옮긴다.
  - **Play로 확인:** EditMode로 확인할 수 없는 것이다. 날짜는 PRD 6장대로 기기(Windows) 날짜를 바꿔 확인한다.
- 완료 조건의 날짜는 예시다. 예: 「12/10」은 2026-12-10이다.

## 순서

| # | 이슈 | 이 이슈만 끝내도 보여 줄 수 있는 동작 | 앞 이슈에서 쓰는 것 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열고 7일 보상 보기 | HUD 출석 버튼을 누르면 창이 열리고, 7칸에 보상 표의 보상이 보인다. 닫기로 닫힌다 | 없음 |
| 2 | 내 출석 상태를 칸과 문구로 보기 | 창을 열면 받은 칸은 체크, 오늘 받을 칸은 강조로 보이고, 안내 문구가 상태에 맞게 나온다 | 1의 창, 칸, 매니저, 보상 표 |
| 3 | 보상 수령하기 | 「보상 수령」을 누르면 그 칸의 골드나 젬이 HUD에 더해지고 칸이 체크로 바뀐다. 다시 켜도 남아 있다 | 2의 엔티티, 저장소, 칸 상태 그리기 |
| 4 | 빨간 점과 자동 열기 | 받을 보상이 있으면 출석 버튼에 빨간 점이 켜지고, 게임에 들어오면 창이 저절로 열린다. 앱에 돌아오면 다시 판정된다 | 3의 수령과 변경 이벤트 |
| 5 | 수령 연출 | 보상을 받는 순간 체크가 튀어나오고, 광선·빛·색종이 연출이 재생된다 | 3의 수령 성공 시점, 1의 창 켜질 때 연출 끄기 |

---

## 이슈 1. 출석 창을 열고 7일 보상 보기

### 설명
HUD의 출석 버튼(`AttendanceButton`)을 누르면 출석 창(`UI_AttendancePopup`)이 열린다. 7칸에는 보상 표(`AttendanceRewardTable.asset`)의 일차, 금액, 재화 아이콘이 보인다. 닫기 버튼으로 닫는다. 보상 표가 잘못되면 게임을 시작할 때 오류로 알린다. 아직 출석 상태(체크, 강조)와 수령은 없다.

### 만드는 것
- **Domain:**
  - `AttendanceReward`(보상 한 줄: 재화 종류, 금액)
  - `AttendanceRewardTableSO`(`Validate()` 포함, ADR-2)
- **Manager:** `AttendanceManager`
  - `OnAwake`에서 보상 표가 연결됐는지 확인하고 `Validate()`를 부른다.
  - 칸의 보상을 돌려주는 `GetReward(int day)`
- **UI:**
  - `UI_AttendanceSlot`: 칸 하나의 일차, 금액, 아이콘을 그린다.
  - `UI_AttendancePopup`: 켜질 때 수령 연출 네 개를 끄고 7칸을 그린다. 닫기 버튼으로 닫는다(ADR-7).
  - `UI_AttendanceButton`: 누르면 창을 연다.
- **데이터:** `Assets/07_Data/AttendanceRewardTable.asset`
  - 젬 10 · 젬 20 · 골드 1,000,000 · 젬 50 · 젬 100 · 젬 500 · 젬 1,000
- **Unity 에디터 작업:**
  - `UI_AttendancePopup`을 GameScene의 `HUD` 아래에 꺼진 상태로 둔다.
  - 칸 7개에 `UI_AttendanceSlot`을 붙이고 연결한다.
  - 매니저 오브젝트를 `--- Manager ---` 아래에 둔다.

### 완료 조건

**EditMode 테스트**
- Given 7줄이고 금액이 모두 0보다 크며 재화 종류가 골드나 젬인 보상 표, When 검사한다, Then 오류가 없다.
- Given 6줄인 보상 표, When 검사한다, Then 「7줄이 아니다」를 담은 예외가 난다.
- Given 4일차 금액이 0인 보상 표, When 검사한다, Then 4일차 금액이 잘못됐다는 예외가 난다.
- Given 2일차 재화 종류가 정의되지 않은 값인 보상 표, When 검사한다, Then 2일차 재화 종류가 잘못됐다는 예외가 난다.
- Given 6줄이면서 3일차 금액이 음수인 보상 표, When 검사한다, Then 두 문제가 한 번의 예외에 함께 담긴다.

**Play로 확인**
- Given GameScene에 로그인해 들어온 상태, When HUD의 달력 아이콘을 누른다, Then 출석 창이 HUD 위에 열린다.
- Given 열린 출석 창, When 칸을 본다, Then 1~7일차에 「젬 10」, 「젬 20」, 「골드 1,000,000」, 「젬 50」, 「젬 100」, 「젬 500」, 「젬 1,000」이 재화 아이콘과 함께 보인다. 프리팹의 임시 글자(「+100 골드」 등)는 보이지 않는다.
- Given 열린 출석 창, When 창을 본다, Then 수령 연출(`FxGlow`, `FxRays`, `FxSparkle`, `Confetti`)이 꺼져 있다.
- Given 열린 출석 창, When 닫기 버튼을 누른다, Then 창이 닫히고 다시 출석 버튼으로 열 수 있다.
- Given 보상 표 에셋의 줄을 6줄로 줄인 상태, When Play를 누른다, Then Console에 보상 표 오류가 나온다.

---

## 이슈 2. 내 출석 상태를 칸과 문구로 보기

### 설명
로그인한 계정의 출석 기록을 불러와 칸 상태(Done / Ready / Wait)와 안내 문구로 보여 준다. 받을 수 있는지와 오늘 받을 칸은 오늘 날짜로 판정한다. 아직 「보상 수령」 버튼은 동작하지 않는다.

### 만드는 것
- **Domain:**
  - `Attendance`, `IReadOnlyAttendance`(ADR-3)
  - 판단 규칙 `CanClaim`, `GetTodayDay`, `GetSlotState`(ADR-4)
  - `SlotState`
  - `IDateProvider`, `DeviceDateProvider`(ADR-1)
  - `IAttendanceRepository`
- **Repository:** `PlayerPrefsAttendanceRepository`의 `Load()`(ADR-8)
  - 값이 없으면 기본값으로 시작한다.
  - 값이 깨졌으면 경고 로그 한 줄을 남기고 기본값으로 시작한다.
- **Manager:** `AttendanceManager`
  - 로그인한 이메일로 저장소를 만들고 기록을 불러온다.
  - 로그인하지 않았으면 LoginScene으로 돌려보낸다.
  - `DeviceDateProvider`를 만든다.
  - 읽기 메서드 `Get()`, `CanClaim`, `GetSlotState(int day)`
- **UI:**
  - `UI_AttendanceSlot`: `Check`(Done)와 `Highlight`(Ready)를 상태에 맞춰 켜고 끈다.
  - `UI_AttendancePopup`: 켜질 때 매니저에서 읽어 칸 상태와 안내 문구(`MessageText`)를 그린다(ADR-5).
  - 「보상 수령」 버튼은 이 이슈에서 건드리지 않는다. 버튼을 켜고 끄는 일과 누르는 일은 이슈 3에서 함께 만든다. 누를 수 있게 보이는데 눌러도 아무 일이 없는 상태를 만들지 않기 위해서다.

### 완료 조건

**EditMode 테스트**
- Given 처음 출석하는 상태(0칸, 날짜 없음), When 오늘(12/10) 날짜로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 1이며, Done 칸은 0개, 1일차는 Ready, 2~7일차는 Wait다.
- Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 같은 날(12/10)로 묻는다, Then 받을 수 없고, 1~3일차는 Done, 4~7일차는 Wait다(Ready 칸 없음).
- Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 다음 날(12/11)로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 4이며, 1~3일차는 Done, 4일차는 Ready다.
- Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 며칠 지난 날(12/15)로 묻는다, Then 받을 수 있고 오늘 받을 칸은 4다(빠진 날이 있어도 1일차로 돌아가지 않는다).
- Given 7칸을 받고 마지막 수령 날짜가 12/10인 상태, When 같은 날(12/10)로 묻는다, Then 받을 수 없고 일곱 칸 모두 Done이다.
- Given 7칸을 받고 마지막 수령 날짜가 12/10인 상태, When 다음 날(12/11)로 묻는다, Then 받을 수 있고, 오늘 받을 칸은 1이며, 1일차는 Ready, 2~7일차는 Wait다.
- Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 그보다 앞선 날(12/5)로 묻는다, Then 받을 수 있다(시계 조작은 막지 않는다).
- Given 칸 수 8 또는 -1, When `Attendance`를 만든다, Then 예외가 난다.
- Given 시각이 들어 있는 날짜(12/10 23:59), When `Attendance`를 만든다, Then 마지막 수령 날짜는 날짜만 남는다(12/10).

**Play로 확인**
- Given 출석 기록이 없는 계정, When 출석 창을 연다, Then 1일차만 강조되고, 체크된 칸은 없으며, 문구는 「오늘 출석 보상을 받으세요.」다.
- Given PlayerPrefs에 그 계정의 칸 수 3과 오늘 날짜를 넣은 상태, When 출석 창을 연다, Then 1~3일차가 체크로 보이고, 강조된 칸이 없으며, 문구는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 그 계정의 칸 수 값을 글자(`abc`) 같은 깨진 값으로 넣은 상태, When GameScene에 들어온다, Then Console에 경고 로그가 한 줄 나오고, 창에는 처음 상태(1일차 강조)가 보인다.
- Given 로그인하지 않고 GameScene을 바로 Play한 상태, When 시작한다, Then LoginScene으로 돌아간다.

---

## 이슈 3. 보상 수령하기

### 설명
오늘 받을 칸에서 「보상 수령」을 누르면 그 칸의 보상을 받는다. 순서는 받을 수 있는지 확인 → 보상 읽어 두기 → 기록하고 저장 → 지급이다(ADR-4). 받은 칸은 바로 체크로 바뀌고, 창은 열린 채 남는다. 기록은 계정마다 저장돼 껐다 켜도 남는다.

### 만드는 것
- **Domain:** `Attendance.TryClaim(DateTime today)`
- **Repository:** `PlayerPrefsAttendanceRepository.Save()`(ADR-8)
- **Manager:** `AttendanceManager`
  - `GetTodayReward()`
  - `TryClaim()`: 기록 → 저장 → `OnAttendanceChanged`
- **UseCase:** `ClaimAttendanceUseCase`의 `CanExecute()`, `Execute()`
- **UI:** `UI_AttendancePopup`
  - 「보상 수령」 버튼을 `CanExecute`로 켜고 끄며, 누르면 `Execute`로 처리한다. 버튼은 이 이슈에서 처음 동작한다.
  - `OnAttendanceChanged`를 받아 칸과 문구를 다시 그린다.

### 완료 조건

**EditMode 테스트**
- Given 처음 출석하는 상태(0칸, 날짜 없음), When 12/10에 수령한다, Then 성공하고, 칸 수는 1, 마지막 수령 날짜는 12/10이다.
- Given 1칸을 받고 마지막 수령 날짜가 12/10인 상태, When 같은 날(12/10)에 다시 수령한다, Then 실패하고 칸 수와 날짜가 그대로다.
- Given 3칸을 받고 마지막 수령 날짜가 12/10인 상태, When 12/15에 수령한다, Then 성공하고 칸 수는 4, 마지막 수령 날짜는 12/15다.
- Given 6칸을 받고 마지막 수령 날짜가 12/10인 상태, When 12/11에 수령한다, Then 성공하고, 칸 수는 7이며 그날은 일곱 칸 모두 Done이다.
- Given 7칸을 받고 마지막 수령 날짜가 12/10인 상태, When 12/11에 수령한다, Then 성공하고, 칸 수는 1이 되며(새 바퀴), 마지막 수령 날짜는 12/11이다.

**Play로 확인**
- Given 출석 기록이 없는 계정, When 출석 창을 연다, Then 「보상 수령」 버튼을 누를 수 있다. Given 오늘 이미 받은 계정, When 출석 창을 연다, Then 버튼을 누를 수 없다.
- Given 출석 기록이 없는 계정으로 연 출석 창, When 「보상 수령」을 누른다, Then HUD의 젬이 10 늘고, 1일차가 체크로 바뀌며, 문구가 「오늘 보상을 받았어요. 내일 또 오세요!」로 바뀐다. 버튼은 누를 수 없게 되고 창은 열린 채 남는다.
- Given 2칸을 받은 계정에서 기기 날짜를 다음 날로 바꾼 상태, When 3일차를 수령한다, Then 골드가 1,000,000 는다. 4일차 보상(젬 50)이 나가지 않는다(수령 순서, ADR-4).
- Given 오늘 보상을 받은 상태, When 게임을 끄고 다시 켜서 같은 계정으로 로그인한다, Then 받은 칸이 체크로 남아 있고 「보상 수령」을 누를 수 없다.
- Given A 계정으로 오늘 보상을 받은 상태, When 게임을 다시 켜서 출석 기록이 없는 B 계정으로 로그인한다, Then B 계정은 1일차가 강조되고 받을 수 있다.
- Given 「보상 수령」 버튼, When 빠르게 두 번 누른다, Then 보상은 한 번만 들어온다.

---

## 이슈 4. 빨간 점과 자동 열기

### 설명
오늘 받을 보상이 있으면 출석 버튼의 빨간 점(`RedDot`)이 켜진다. 받을 보상이 있는 상태로 GameScene에 들어오면 출석 창이 저절로 한 번 열린다. 앱이 백그라운드에서 돌아오면 매니저가 변경 이벤트를 한 번 내고, 빨간 점과 열린 출석 창이 다시 그려진다(ADR-5).

### 만드는 것
- **Manager:** `AttendanceManager.OnApplicationFocus(true)`에서 `OnAttendanceChanged`를 한 번 낸다.
- **UI:** `UI_AttendanceButton`
  - `Start`에서 `OnAttendanceChanged`를 구독하고, `OnDestroy`에서 해제한다.
  - 빨간 점을 `CanClaim`으로 켜고 끈다.
  - 시작할 때 받을 수 있으면 출석 창을 한 번 연다.
- **UI:** `UI_AttendancePopup`은 열려 있는 동안 `OnAttendanceChanged`를 받아 다시 그린다(이슈 3에서 구독한 것을 그대로 쓴다).

### 완료 조건

**EditMode 테스트**
- 없음. 빨간 점의 판단은 이슈 2의 `CanClaim` 테스트로 확인했다. 이 이슈의 동작은 모두 Unity 생명주기와 화면이라 Play로 확인한다.

**Play로 확인**
- Given 오늘 받을 보상이 있는 계정, When GameScene에 들어온다, Then 출석 창이 저절로 한 번 열리고, 출석 버튼에 빨간 점이 켜져 있다.
- Given 저절로 열린 창, When 받지 않고 닫는다, Then 창이 다시 저절로 열리지 않고, 빨간 점은 켜진 채 남는다.
- Given 빨간 점이 켜진 상태, When 출석 창에서 「보상 수령」을 누른다, Then 빨간 점이 꺼진다.
- Given 오늘 이미 받은 계정, When GameScene에 들어온다, Then 출석 창이 저절로 열리지 않고 빨간 점도 꺼져 있다.
- Given 오늘 이미 받고 빨간 점이 꺼진 상태, When 기기 날짜를 다음 날로 바꾼 뒤 Game 창을 다시 눌러 포커스를 돌려준다, Then 빨간 점이 켜진다. 출석 창이 열려 있었다면 다음 칸이 강조로 바뀌고 「보상 수령」을 누를 수 있게 된다.

---

## 이슈 5. 수령 연출

### 설명
「보상 수령」에 성공하는 순간 DOTween으로 연출을 재생한다. 받은 칸의 체크는 펀치 스케일로 튀어나오고, 광선(`FxRays`)은 회전하며, 빛(`FxGlow`) · 반짝임(`FxSparkle`) · 색종이(`Confetti`)는 페이드된다. 창이 꺼지면 진행 중인 트윈을 멈추고 연출을 끈다(ADR-7, PRD 맨 위 「정의서와 다른 곳」).

### 만드는 것
- **UI:** `UI_AttendancePopup`
  - 수령 성공 시 연출 재생
  - 창이 꺼질 때(`OnDisable`) 트윈 `Kill`과 연출 끄기
- **UI:** `UI_AttendanceSlot`: 체크 펀치 스케일

### 완료 조건

**EditMode 테스트**
- 없음. 연출은 화면과 트윈이라 Play로 확인한다.

**Play로 확인**
- Given 받을 수 있는 출석 창, When 「보상 수령」을 누른다, Then 받은 칸의 체크가 튀어나오고, 광선이 돌며, 빛 · 반짝임 · 색종이가 나타났다가 사라진다.
- Given 받을 수 없는 출석 창(오늘 이미 받음), When 창을 연다, Then 연출이 하나도 보이지 않는다.
- Given 연출이 재생되는 중, When 닫기 버튼으로 창을 닫았다가 다시 연다, Then 연출이 꺼진 상태로 열리고 Console에 DOTween 경고나 오류가 없다.
- Given 연출이 끝난 상태, When 창을 본다, Then 칸은 체크로 남고, 연출 오브젝트는 모두 꺼져 있다.
