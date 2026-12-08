---
name: tdd-auto-loop
description: 이슈 번호(또는 2-5 같은 범위)를 받아 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋을 사람에게 묻지 않고 끝까지 진행한다. 단계마다 서브에이전트를 따로 띄우고 결과는 JSON으로만 받는다. 화면 연결과 Play 확인은 하지 않고 끝날 때 사람이 볼 목록으로 남긴다. "/tdd-auto-loop 2", "이슈 2~5 자동으로 돌려 줘" 같은 요청에 쓴다.
argument-hint: "[이슈 번호 또는 범위] (예: 2, 2-5, attendance 2-5)"
---

# TDD 자율 루프 (tdd-auto-loop)

이슈를 받아 TDD 이슈 사이클을 사람에게 묻지 않고 끝까지 진행한다. 화면을 보는 Play 확인은 하지 않고, 끝날 때 사람이 볼 목록으로 남긴다.

입력: `$ARGUMENTS`

## TDD 이슈 사이클

이 프로젝트에서 이슈 하나를 만드는 순서다. CLAUDE.md에 「TDD 이슈 사이클」 절이 생기면 그쪽을 따르고, 없으면 아래 표를 기준으로 한다.

| 단계 | 하는 일 | 쓰는 것 | 이 루프에서 |
| --- | --- | --- | --- |
| 1 | 시그니처와 테스트 시나리오 | `test-scenarios` Skill | 한다 |
| 2 | 실패하는 테스트(Red) | `tdd-red` Skill | 한다 |
| 3 | 최소 구현(Green) | `tdd-green` Skill | 한다 |
| 4 | 화면 연결과 Play 확인 | 사람 + Editor | **하지 않는다.** 목록으로 남긴다 |
| 5 | 완료 조건 검증 | `ac-verifier` 에이전트 | 한다 |
| 6 | 구조 고치기(Refactor) | `tdd-refactor` Skill | 한다 |
| 7 | 커밋 | git | 한다 |

## 입력 읽기

- `2`: 이슈 2 하나를 돌린다.
- `2-5`: 이슈 2, 3, 4, 5를 차례로 돌린다. 한 이슈가 STOP이면 거기서 멈추고 뒤 이슈는 시작하지 않는다.
- `attendance 2-5`처럼 기능 이름이 오면 그 기능을 쓴다. 없으면 `docs/features/*/issues.md`를 찾는다. 하나뿐이면 그 기능을 쓰고, 여럿이면 입력이 모호하므로 시작하지 않고 끝낸다(아래 「끝날 때」에 이유를 적는다).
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
| 완료 조건 검증 | `ac-verifier` | `.claude/agents/ac-verifier.md` |
| Refactor | `general-purpose` | `.claude/skills/tdd-refactor/SKILL.md` |

서브에이전트 요청은 이 틀로 쓴다.

````text
너는 tdd-auto-loop의 {단계} 단계를 맡는다.
프로젝트 루트: C:\Users\skkug\CapybaraClicker
대상: {기능} 이슈 {N}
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

**「자율 모드」 세 줄은 모든 서브에이전트 요청 끝에 그대로 붙인다.**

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
- `issue-{N}.md`가 이미 있으면 STOP이다(이어서 할지 새로 쓸지는 사람이 정한다).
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

## 4단계. 화면 연결과 Play 확인: 하지 않는다

- UI 연결, 씬·프리팹 수정, Play 확인은 하지 않는다.
- 1단계의 `play_conditions`를 「Play로 확인」 목록에 그대로 남긴다.

## 5단계. 완료 조건 검증

`ac-verifier`로 띄운다(Green과 다른 서브에이전트). 단계별 추가 지시:
- 「Play로 확인」 조건은 코드가 있는지만 보고, 화면 연결이 없어 동작하지 않는 것은 `play` 목록에 「사람이 연결 필요」로 적는다. 이것만으로 STOP하지 않는다.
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
4. 커밋 메시지: `feat: 출석 이슈 {N} {이슈 제목}`. 끝에 attribution 줄을 붙인다(세션의 git 지침에 있는 `Co-Authored-By` 줄).
5. 커밋 해시를 진행 보고에 적는다.

푸시는 하지 않는다.

## EditMode 조건이 없는 이슈

- 1단계 시나리오는 하되, EditMode 시나리오 5개 조건은 보지 않는다.
- 2단계 Red와 3단계 Green은 건너뛴다. 진행 보고에 `[Red] 건너뜀(EditMode 조건 없음)`, `[Green] 건너뜀(EditMode 조건 없음)`으로 쓴다.
- 이슈의 모든 완료 조건을 「Play로 확인」 목록에 남긴다.
- 5단계 검증은 `play` 목록만 채운다. 6단계 Refactor는 바뀐 코드가 없으면 건너뛴다.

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
| 검증 | OK | EditMode 조건 4개 모두 충족 |
| Refactor | OK | 고친 것 1, 건너뛴 것 1 |
| 커밋 | OK | 3f2a1c9 |

### Play로 확인 (사람이 볼 것)

화면 연결(사이클 4단계)을 하지 않았다. 연결한 뒤 Play에서 확인한다.

- [ ] Given …, When …, Then … (사람이 연결 필요)
```

범위를 돌렸으면 마지막 보고 맨 위에 이슈별 한 줄 요약(OK / STOP과 단계)을 먼저 적는다.
