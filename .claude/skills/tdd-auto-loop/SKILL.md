---
name: tdd-auto-loop
description: 기능 이름과 이슈 번호(또는 1-3 같은 범위)를 받아 시나리오 → Red → Green → 테스트 없는 구현(Manager 생명주기·UI 스크립트, EditMode 조건이 없는 이슈 포함) → 완료 조건 검증 → Refactor → 커밋을 사람에게 묻지 않고 끝까지 진행한다. 단계마다 서브에이전트를 따로 띄우고 결과는 JSON으로만 받는다. 화면 연결과 Play 확인도 Unity Editor MCP로 하고, 자동으로 확인할 수 없는 조건만 사람이 볼 목록으로 남긴다. "/tdd-auto-loop fever 1", "/tdd-auto-loop fever 1-3", "피버 이슈 1~3 자동으로 돌려 줘" 같은 요청에 쓴다.
argument-hint: "[기능] [이슈 번호 또는 범위] (예: fever 1, fever 1-3, attendance 2)"
---

# TDD 자율 루프 (tdd-auto-loop)

이슈를 받아 TDD 이슈 사이클을 사람에게 묻지 않고 끝까지 진행한다. 화면 연결과 Play 확인도 Unity Editor MCP로 하고, 자동으로 확인할 수 없는 조건만 끝날 때 사람이 볼 목록으로 남긴다.

입력: `[기능] 이슈번호` 또는 `[기능] 시작-끝` 꼴의 `$ARGUMENTS`

## TDD 이슈 사이클

이 프로젝트에서 이슈 하나를 만드는 순서다. CLAUDE.md에 「TDD 이슈 사이클」 절이 생기면 그쪽을 따르고, 없으면 아래 표를 기준으로 한다.

| 단계 | 하는 일 | 쓰는 것 | 이 루프에서 |
| --- | --- | --- | --- |
| 1 | 시그니처와 테스트 시나리오 | `test-scenarios` Skill | 한다 |
| 2 | 실패하는 테스트(Red) | `tdd-red` Skill | 한다 |
| 3 | 최소 구현(Green) | `tdd-green` Skill | 한다 |
| 3b | 테스트 없는 구현(EditMode로 못 보는 「만드는 것」) | 서브에이전트 | 한다 |
| 4 | 화면 연결과 Play 확인 | 서브에이전트 + Unity Editor MCP | 한다. 확인할 수 없는 조건만 목록으로 남긴다 |
| 5 | 완료 조건 검증 | `ac-verifier` 에이전트 | 한다 |
| 6 | 구조 고치기(Refactor) | `tdd-refactor` Skill | 한다 |
| 7 | 커밋 | git | 한다 |

## 입력 읽기

- 기능 이름을 먼저, 이슈 번호를 뒤에 쓴다. 기능 이름은 `docs/features/` 아래 폴더 이름이다(예: `fever`, `attendance`). 그 폴더가 없으면 시작하지 않고 끝낸다.
- `fever 1`: 피버 이슈 1 하나를 돌린다.
- `fever 1-3`: 피버 이슈 1, 2, 3을 차례로 돌린다. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 시작하지 않는다.
- 기능 이름 없이 번호만 오면(`2`, `2-5`) `docs/features/*/` 폴더가 하나일 때만 그 기능을 쓴다. 여럿이면 입력이 모호하므로 시작하지 않고 끝낸다(아래 「끝날 때」에 이유와 있는 기능 폴더 목록을 적는다).
- 기능의 한국어 이름은 `docs/features/{기능}/issues.md` 제목(`# {한국어 이름} 이슈 목록`)에서 읽어 둔다. 커밋 메시지에 쓴다.
- 번호를 읽을 수 없으면 시작하지 않고 끝낸다.

## 기본 동작

- **사람의 동의 없이 끝까지 간다.** 이 Skill을 부른 것이 곧 모든 단계의 승인이다.
- **각 단계는 Agent(Task) 도구로 서브에이전트를 따로 띄워 실행한다.** 한 서브에이전트가 두 단계를 하지 않는다.
- **서브에이전트는 끝날 때 결과 JSON 한 블록만 돌려준다.**
- 서브에이전트는 `run_in_background: false`로 띄운다. 다음 단계가 앞 단계 결과에 기대기 때문이다.

## 나누어 실행하기

- **이 세션(오케스트레이터)은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read하지 않고, `git diff`로 코드 내용을 보지 않는다. 코드는 서브에이전트만 본다.
- 이 세션이 직접 하는 일은 다음뿐이다.
  - `docs/features/{기능}/issues.md`, `issue-{N}.md` 읽기와 「자율 루프 결과」·「자율 루프 STOP」 절 쓰기
  - `git status --short`, `git diff --name-only`, `git add`, `git commit`(파일 이름만 다룬다)
  - 서브에이전트 띄우기와 JSON 검사
- **완료 조건 검증은 `ac-verifier` 에이전트로 한다.** Green을 한 서브에이전트와 반드시 다른 서브에이전트다. `ac-verifier`가 에이전트 목록에 없으면(세션을 다시 시작하기 전), `general-purpose`에 `model: sonnet`을 주고 `.claude/agents/ac-verifier.md`를 읽고 그대로 따르게 한다. 그때도 Read, Grep, Glob만 쓰게 한다.

| 단계 | subagent_type | 따르는 문서 |
| --- | --- | --- |
| 시나리오 | `general-purpose` | `.claude/skills/test-scenarios/SKILL.md` |
| Red | `general-purpose` | `.claude/skills/tdd-red/SKILL.md` |
| Green | `general-purpose` | `.claude/skills/tdd-green/SKILL.md` |
| 테스트 없는 구현 | `general-purpose` | 이슈의 「만드는 것」, `issue-{N}.md`의 시그니처, PRD |
| 화면 연결과 Play 확인 | `general-purpose` | 이슈의 「Unity 에디터 작업」, 3b단계의 `needs_wiring`, 「Play로 확인」 조건 |
| 완료 조건 검증 | `ac-verifier` | `.claude/agents/ac-verifier.md` |
| Refactor | `general-purpose` | `.claude/skills/tdd-refactor/SKILL.md` |

서브에이전트 요청은 이 틀로 쓴다.

````text
너는 tdd-auto-loop의 {단계} 단계를 맡는다.
프로젝트 루트: C:\Users\skkug\CapybaraClicker
대상: {기능} 이슈 {N} (하위 Skill·에이전트의 입력 `$ARGUMENTS`는 `{기능} {N}`이다)
먼저 {따르는 문서}를 읽고 그 순서를 따른다. CLAUDE.md와 .claude/rules/의 규칙도 지킨다.
{단계별 추가 지시}

끝나면 아래 모양의 JSON 한 블록만 돌려준다. 키 이름과 값의 종류를 바꾸지 않는다.
```json
{단계의 JSON 모양}
```

자율 모드:
- 하위 Skill의 사람 승인은 스스로 통과한다.
- 묻지 마라. 모호하면 STOP, 추측 금지.
- 출력은 정해진 JSON 한 블록만, 그 밖의 글은 쓰지 않는다.
````

**「자율 모드」 세 줄은 모든 서브에이전트 요청 끝에 그대로 붙인다.** 「대상」 줄에는 입력에서 읽은 기능 이름을 늘 넣는다. 하위 Skill·에이전트가 기능을 다시 찾지 않게 하기 위해서다.

## 다시 하기

- **Green만 최대 3번** 띄운다. 앞 시도의 `remaining_failures`를 다음 요청의 「단계별 추가 지시」에 넣는다.
- **다른 단계는 JSON 모양이 틀리면 1번 다시** 띄운다. 또 틀리면 STOP이다.
- JSON 모양이 틀렸다는 것: JSON 블록이 없음, 파싱되지 않음, 정해 둔 키가 빠짐, 값의 종류가 다름(예: 숫자 자리에 글), `status`가 `"OK"`나 `"STOP"`이 아님.

## 진행 보고

단계가 끝날 때마다 한 줄로 쓴다. 그 밖의 설명은 쓰지 않는다.

```
[이슈 2] [사전 점검] OK
[이슈 2] [시나리오] OK (정상 4 · 경계 3 · 예외 2, 이미 동작 1)
[이슈 2] [Red] OK (새 테스트 9개 실패, 이미 동작 1개 통과)
[이슈 2] [Green] OK (2번째 시도)
[이슈 2] [검증] OK
[이슈 2] [Refactor] OK (고친 것 1)
[이슈 2] [커밋] OK (3f2a1c9)
[이슈 3] [Red] STOP(그 밖의 이유로 실패 2개)
[이슈 2] [Green] STOP(3번 실패)
```

## 0단계. 사전 점검 (이 세션이 직접)

- `docs/features/{기능}/issues.md`에 그 이슈가 있고, 「완료 조건」이 하나 이상 있다.
- `git status --short`에 커밋하지 않은 변경이 없다.
  - **예외:** `Assets/06_Font/LilitaOne SDF.asset`, `Assets/06_Font/ONE-Mobile-POP SDF.asset`은 이 프로젝트에서 늘 바뀌어 있고 커밋하지 않는 파일이다. 이 두 줄은 무시한다.
- 앞 이슈의 「만드는 것」이 지금 코드에 있는지는 시나리오 단계가 본다.
- `docs/features/{기능}/issue-{N}.md`가 이미 있으면 STOP이다(이어서 할지 새로 쓸지는 사람이 정한다).
- 이슈의 완료 조건을 EditMode 조건과 「Play로 확인」 조건으로 나눠 적어 둔다. EditMode 조건이 하나도 없으면 Red와 Green을 건너뛴다(아래 「EditMode 조건이 없는 이슈」).

STOP 조건: 이슈가 없음, 완료 조건이 없음, 무시할 두 줄 밖의 변경이 있음, `issue-{N}.md`가 이미 있음.

## 1단계. 시나리오

단계별 추가 지시:
- `test-scenarios` Skill의 [승인 1]과 [승인 2]를 스스로 통과하고, `issue-{N}.md`의 상태를 「시그니처 승인(자율) / 시나리오 승인(자율)」로 적는다.
- 지금 코드로 이미 통과할 것이 확실한 시나리오는 줄 끝에 `[이미 동작]`을 붙인다. 근거(어느 코드가 이미 그 일을 하는지)를 `already_working`에 적는다. 확실하지 않으면 붙이지 않는다.
- PRD의 ADR과 다르게 정해야 할 것 같으면 STOP이다.

JSON:
```json
{
  "stage": "scenarios",
  "status": "OK",
  "issue_file": "docs/features/attendance/issue-2.md",
  "counts": { "normal": 4, "boundary": 3, "exception": 2 },
  "already_working": [
    { "scenario": "경계 3", "reason": "AttendanceRewardTableSO.GetReward가 이미 범위를 검사한다" }
  ],
  "editmode_conditions": 4,
  "play_conditions": [
    "Given 오늘 받은 상태, When 창을 연다, Then 받은 칸에 체크가 보인다"
  ],
  "stop_reason": null
}
```

STOP 조건:
- EditMode 시나리오가 5개보다 적다(EditMode 완료 조건이 있는 이슈만).
- EditMode 완료 조건 중 짝지은 시나리오가 없는 것이 있다.
- PRD와 맞지 않거나, 이슈 범위·시그니처를 정하는 데 추측이 필요하다.

## 2단계. Red

단계별 추가 지시:
- `tdd-red` Skill대로 stub과 테스트를 만들고 컴파일한 뒤 EditMode 테스트를 모두 돌린다.
- 새 테스트마다 실패 이유를 셋 중 하나로 나눈다.
  - `not_implemented`: 구현이 없어서(`NotImplementedException`)
  - `existing_code_not_yet`: 있는 코드가 아직 그 일을 하지 않아서(기대값과 실제값이 다른 단언 실패이고, 테스트 코드는 맞다)
  - `other`: 그 밖(컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert, 에셋이 없어서)
- 처음부터 통과한 새 테스트는 시나리오 번호와 함께 `passed_from_start`에 적는다.
- 씬, 프리팹, 에셋은 만들지 않는다.

JSON:
```json
{
  "stage": "red",
  "status": "OK",
  "new_tests": 10,
  "failures": { "not_implemented": 7, "existing_code_not_yet": 2, "other": 0 },
  "other_details": [],
  "passed_from_start": [ { "test": "AttendanceTests.같은_날이면_받을_수_없다", "scenario": "경계 3" } ],
  "existing_tests": { "passed": 51, "failed": 0 },
  "test_files": [ "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs" ],
  "stub_files": [ "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs" ],
  "stop_reason": null
}
```

이 세션이 JSON으로 판단할 STOP 조건:
- `failures.other`가 1 이상이다.
- `passed_from_start`에 1단계에서 `[이미 동작]`으로 표시하지 않은 시나리오가 있다.
- `existing_tests.failed`가 1 이상이다(기존 테스트가 깨졌다).
- 컴파일이 되지 않는다, Unity Editor에 연결되지 않는다, 테스트가 시간 안에 끝나지 않는다.

Red가 OK이면, 이 세션은 `git status --short`로 테스트 파일 목록을 적어 둔다. Green 뒤에 테스트 파일이 바뀌지 않았는지 볼 때 쓴다.

## 3단계. Green (최대 3번)

단계별 추가 지시:
- `tdd-green` Skill대로 실패하는 테스트를 하나씩 통과시킨다.
- 테스트 파일은 고치지 않는다. 테스트를 고쳐야만 통과할 것 같으면 고치지 말고 STOP으로 돌려준다.
- 2·3번째 시도라면: 「앞 시도에서 남은 실패: {remaining_failures}」를 함께 준다.

JSON:
```json
{
  "stage": "green",
  "status": "OK",
  "attempt": 1,
  "before_failed": 9,
  "after": { "passed": 61, "failed": 0 },
  "remaining_failures": [],
  "changed_files": [ "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs" ],
  "checked_scenarios": 10,
  "needs_test_change": false,
  "stop_reason": null
}
```

이 세션이 판단할 것:
- `after.failed`가 0이고 `needs_test_change`가 false면 OK다.
- 그 밖이면 다시 띄운다. 3번째에도 남으면 STOP(3번 실패)이다.
- `needs_test_change`가 true면 바로 STOP(테스트를 고쳐야 통과)이다.
- OK여도, `git diff --name-only`로 Red 때 적어 둔 테스트 파일이 Red 뒤에 바뀌었는지 본다. 바뀌었으면 STOP(테스트를 고침)이다. 내용은 보지 않는다.

## 3b단계. 테스트 없는 구현

EditMode 테스트로 덮지 않는 「만드는 것」을 쓴다. Manager의 Unity 생명주기(`OnAwake`, `OnApplicationFocus`, 씬 전환), UI 스크립트(`UI_*`의 그리기, 이벤트 구독, 버튼 처리, DOTween 연출) 같은 것이다. 이 단계가 없으면 EditMode 조건이 없는 이슈(예: 빨간 점, 연출)는 코드가 하나도 생기지 않는다.

- Green이 OK인 뒤에 띄운다. Red와 Green을 건너뛴 이슈(EditMode 조건 없음)는 시나리오 뒤에 띄운다.
- Green과 다른 서브에이전트로 띄운다.
- 「만드는 것」이 이미 모두 있으면(Green이 다 썼으면) 아무것도 바꾸지 않고 OK와 빈 `changed_files`를 돌려준다. 진행 보고에 `[구현] OK (바꿀 것 없음)`으로 쓴다.

단계별 추가 지시:
- 이슈의 「만드는 것」과 `issue-{N}.md`의 시그니처, PRD의 ADR대로 C# 코드를 쓴다. 이미 있는 것은 다시 쓰지 않는다.
- 「Unity 에디터 작업」(씬·프리팹·에셋 수정, Inspector 연결)은 하지 않는다. 대신 사람이 연결해야 할 필드와 오브젝트를 `needs_wiring`에 적는다.
- 테스트 파일은 고치지 않는다. 고친 뒤 컴파일 오류가 없어야 하고, EditMode 테스트가 모두 통과해야 한다.
- 근거 없이 추측해야 하는 것(어느 매니저에서 값을 읽는지, 문구, 순서)은 기존 코드·PRD·spec-fixed에서 찾는다. 없으면 STOP.

JSON:
```json
{
  "stage": "implement",
  "status": "OK",
  "implemented": [ { "item": "UI_AttendanceButton 빨간 점", "where": "Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs" } ],
  "needs_wiring": [ "UI_AttendanceButton의 _redDot에 RedDot 오브젝트 연결" ],
  "after": { "passed": 93, "failed": 0 },
  "changed_files": [ "Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs" ],
  "stop_reason": null
}
```

이 세션이 판단할 STOP 조건:
- `after.failed`가 1 이상이다.
- 테스트 파일이 바뀌었다. Red 뒤(Red를 건너뛰었으면 이 단계 전)에 적어 둔 `git hash-object` 값과 비교한다. 내용은 보지 않는다.

`needs_wiring`은 「Play로 확인」 목록 위에 「먼저 연결할 것」으로 옮겨 적는다.

## 4단계. 화면 연결과 Play 확인

3b단계 뒤에 띄운다. Green·3b와 다른 서브에이전트다. Unity Editor MCP 도구(`mcp__unity-editor-mcp__*`)를 ToolSearch로 불러 쓴다.

단계별 추가 지시:
- **연결:** 이슈의 「Unity 에디터 작업」과 3b단계의 `needs_wiring`을 Unity Editor에서 한다(씬 Hierarchy 묶음, 프리팹 자식 이름은 CLAUDE.md대로). 씬·프리팹을 저장한다. `.unity`, `.prefab`, `.asset` 파일을 텍스트로 직접 고치지 않는다.
- **Play 확인:** 1단계의 `play_conditions`를 하나씩 Play 모드에서 확인한다. 게임은 `LoginScene`에서 시작한다.
  - 상태 준비(PlayerPrefs 값 넣기, 로그인)는 `script_eval`이나 `runtime_simulate_pointer`로 한다. 로그인이 필요하면 테스트용 계정(`tdd-loop-{기능}-{이슈}@test.local` 같은)으로 회원가입·로그인한다.
  - 「기기 날짜를 바꾼다」는 조건은, 저장된 마지막 수령 날짜를 하루 앞으로 당기는 것처럼 같은 판정을 내는 상태로 바꿔 확인해도 된다. 그렇게 했으면 `how`에 적는다.
  - 확인은 `capture_game_view` 화면, `gameobject_find`·`component_get_properties`로 읽은 상태(켜짐, 글자), `console_get` 로그로 한다. 근거를 `evidence`에 적는다.
  - 서버가 없거나, 실제 앱 백그라운드 전환처럼 Editor에서 만들 수 없는 조건은 `not_checkable`로 두고 이유를 적는다. 추측으로 `pass`를 주지 않는다.
- 끝나면 Play 모드를 멈추고, 테스트용으로 넣은 PlayerPrefs 값을 지운다.
- 코드는 고치지 않는다. 연결만으로 안 되고 코드를 고쳐야 하면 그 조건을 `fail`로 두고 `reason`에 적는다.
- 확인한 뒤 EditMode 테스트를 모두 돌려 깨지지 않았는지 본다.

JSON:
```json
{
  "stage": "play",
  "status": "OK",
  "wired": [ "HUD/UI_AttendancePopup의 Slot1~7에 _check, _highlight 연결" ],
  "checks": [
    { "condition": "Given …, When …, Then …", "result": "pass", "how": "PlayerPrefs에 칸 수 3, 어제 날짜를 넣고 창을 염", "evidence": "Slot4/Highlight activeSelf true, MessageText 「오늘 출석 보상을 받으세요.」", "reason": null }
  ],
  "tests_after": { "passed": 93, "failed": 0 },
  "changed_files": [ "Assets/00_Scene/GameScene.unity" ],
  "stop_reason": null
}
```

`result`는 `"pass"`, `"fail"`, `"not_checkable"` 중 하나다.

이 세션이 판단할 STOP 조건:
- `checks`에 `"fail"`이 하나라도 있다.
- `tests_after.failed`가 1 이상이다.
- Unity Editor에 연결되지 않는다.

`not_checkable`만 있으면 STOP하지 않는다. 그 조건은 「Play로 확인(사람이 볼 것)」 목록에 이유와 함께 남긴다. `pass`한 조건은 「Play 확인 결과」에 `[x]`로 적는다.

진행 보고: `[이슈 3] [Play] OK (통과 5 · 확인 못 함 1)`.

## 5단계. 완료 조건 검증

`ac-verifier`로 띄운다(Green과 다른 서브에이전트). 입력으로 `{기능} {N}`을 넘긴다. 단계별 추가 지시:
- 「Play로 확인」 조건은 코드가 있는지 보고, 4단계 Play 확인 결과(`pass` / `not_checkable`)를 `note`에 함께 적는다.
- 코드 자체가 없거나 stub(`NotImplementedException`)이면 `code_exists`를 false로 하고 무엇이 빠졌는지 `note`에 적는다.
- 이 루프에서는 Markdown 보고서 대신 아래 JSON만 돌려준다.

JSON:
```json
{
  "stage": "verify",
  "status": "OK",
  "editmode": [
    { "condition": "Given 처음 출석, When 오늘로 묻는다, Then 받을 수 있다", "result": "met", "evidence": "AttendanceTests.처음이면_받을_수_있다, Attendance.cs:31", "missing": null }
  ],
  "play": [
    { "condition": "Given 받을 수 있는 날, When 창을 연다, Then 오늘 칸이 강조된다", "code_exists": true, "note": "사람이 연결 필요" }
  ],
  "missing_boundaries": [],
  "suggested_scenarios": [],
  "stop_reason": null
}
```

`result`는 `"met"`, `"partial"`, `"unmet"` 중 하나다.

이 세션이 판단할 STOP 조건:
- `editmode`에 `"partial"`이나 `"unmet"`이 하나라도 있다(완료 조건이 충족되지 않는다).
- `missing_boundaries`가 비어 있지 않다.
- `play`에 `code_exists`가 false인 것이 있다(3b단계에서 「만드는 것」을 다 쓰지 못했다).
- STOP이면 `suggested_scenarios`를 「자율 루프 STOP」 절에 옮겨 적는다.

## 6단계. Refactor

단계별 추가 지시:
- `tdd-refactor` Skill의 승인 목록은 스스로 승인한다. 단, 위험이 「없음」인 항목만 고친다. `[SerializeField]` 필드 이름 변경, 공개 시그니처 변경, 새 추상화가 필요한 항목은 고치지 않고 `skipped`에 적는다.
- 고칠 것이 없으면 아무것도 바꾸지 않고 OK를 돌려준다.

JSON:
```json
{
  "stage": "refactor",
  "status": "OK",
  "baseline_passed": 61,
  "fixed": [ { "kind": "불필요한 복잡도", "where": "UI_AttendanceSlot.cs:14", "before": "글자를 직접 씀", "after": "상수로 뺌" } ],
  "skipped": [ { "kind": "중복", "where": "…", "reason": "새 추상화가 필요" } ],
  "after": { "passed": 61, "failed": 0 },
  "reverted": [],
  "changed_files": [ "Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs" ],
  "stop_reason": null
}
```

이 세션이 판단할 STOP 조건:
- `after.failed`가 1 이상이거나 `after.passed`가 `baseline_passed`와 다르다(리팩터 뒤 테스트가 깨진다).
- `reverted`가 있는데 그 뒤 `after`가 다 통과하지 않는다.

## 7단계. 커밋 (이 세션이 직접)

1. `issue-{N}.md` 끝에 「자율 루프 결과」 절을 쓴다(아래 「끝날 때」의 표와 목록).
2. `git status --short`로 바뀐 파일을 본다.
3. **이번 이슈의 파일만** `git add`한다.
   - 넣는 것: `docs/features/{기능}/issue-{N}.md`, 각 단계 JSON의 `test_files`, `stub_files`, `changed_files`에 나온 파일과 그 `.meta`, 그 파일들이 든 새 폴더의 `.meta`
   - 빼는 것: 글꼴 에셋 두 개, 위 목록에 없는 파일
   - 위 목록에 없는 변경이 남아 있으면 STOP이다(어디서 왔는지 모르는 변경).
4. 커밋 메시지: `feat: {기능 한국어 이름} 이슈 {N} {이슈 제목}`(예: `feat: 피버 모드 이슈 1 …`). 기능 한국어 이름은 「입력 읽기」에서 `issues.md` 제목으로 읽어 둔 것이다. 끝에 attribution 줄을 붙인다(세션의 git 지침에 있는 `Co-Authored-By` 줄).
5. 커밋 해시를 진행 보고에 적는다.

푸시는 하지 않는다.

## EditMode 조건이 없는 이슈

- 1단계 시나리오는 하되, EditMode 시나리오 5개 조건은 보지 않는다.
- 2단계 Red와 3단계 Green은 건너뛴다. 진행 보고에 `[Red] 건너뜀(EditMode 조건 없음)`, `[Green] 건너뜀(EditMode 조건 없음)`으로 쓴다.
- **3b단계 테스트 없는 구현은 한다.** 이 이슈의 「만드는 것」은 모두 여기서 쓴다.
- 이슈의 모든 완료 조건을 4단계 Play 확인으로 본다.
- 5단계 검증은 `play` 목록만 채우고, `code_exists`가 모두 true여야 OK다. 6단계 Refactor는 바뀐 코드가 없으면 건너뛴다.

## STOP

- STOP이면 그 이슈에서 곧바로 멈춘다. 다음 단계와 다음 이슈를 시작하지 않는다. 사람에게 묻지 않는다.
- `issue-{N}.md` 끝에 「자율 루프 STOP」 절을 쓴다. `issue-{N}.md`가 아직 없으면(0단계 STOP) 이 세션의 마지막 보고에만 적는다.

```markdown
## 자율 루프 STOP

- 일시: 2026-12-08
- 단계: Green
- 이유: 3번 시도 뒤에도 실패 2개
- 남은 실패: AttendanceTests.…
- 다음에 사람이 할 일: …
- 더할 시나리오(검증 단계에서 멈췄으면): …
```

- STOP한 이슈는 커밋하지 않는다. 작업 트리는 그대로 둔다(사람이 보고 이어서 하거나 되돌린다).
- Stop 훅 알림: Red나 Green에서 멈추면 `4.Domain`에 실패하는 테스트가 남아 Stop 훅이 이 세션을 한 번 막는다. 그때는 테스트를 고치지 말고 「자율 루프 STOP: {단계} — {이유}」라고만 답한다.

## 끝날 때

이슈마다 아래를 남긴다. OK로 끝난 이슈는 `issue-{N}.md`의 「자율 루프 결과」 절에(커밋 전에), STOP한 이슈는 「자율 루프 STOP」 절에 적고, 이 세션의 마지막 보고에도 같은 내용을 쓴다.

```markdown
## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | |
| 시나리오 | OK | 정상 4 · 경계 3 · 예외 2, 이미 동작 1 |
| Red | OK | 새 테스트 10개 중 9개 실패(구현 없음 7, 아직 안 함 2) |
| Green | OK | 2번째 시도, 61개 통과 |
| 구현 | OK | Manager 생명주기·UI 2곳, 먼저 연결할 것 3 |
| Play | OK | 연결 2, 통과 4 · 확인 못 함 1 |
| 검증 | OK | EditMode 조건 4개 모두 충족 |
| Refactor | OK | 고친 것 1, 건너뛴 것 1 |
| 커밋 | OK | 3f2a1c9 |

### Play 확인 결과

- [x] Given …, When …, Then … (어떻게 확인했는지)

### Play로 확인 (사람이 볼 것)

자동으로 확인하지 못한 조건이다.

- [ ] Given …, When …, Then … (확인 못 한 이유)
```

Refactor가 코드를 고쳤으면 4단계 연결은 그대로 두고, 커밋 전에 EditMode 테스트만 다시 본다.

범위를 돌렸으면 마지막 보고 맨 위에 이슈별 한 줄 요약(OK / STOP과 단계)을 먼저 적는다.
