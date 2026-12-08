---
name: tdd-red
description: 승인된 테스트 시나리오(docs/features/{기능}/issue-{N}.md)를 실패하는 NUnit EditMode 테스트로 바꾼다. 시그니처대로 stub을 만들어 컴파일되게 하고, 새 테스트가 「구현이 없어서」 실패하는지 확인한다. "/tdd-red fever 1", "/tdd-red attendance 2", "피버 이슈 1 실패하는 테스트 만들어 줘" 같은 요청에 쓴다.
argument-hint: "[기능] [이슈 번호] (예: fever 1, attendance 2)"
---

# 실패하는 테스트 만들기 (tdd-red)

승인된 테스트 시나리오를 실패하는 테스트 코드로 바꾼다. TDD의 Red 단계다.

입력: `[기능] 이슈번호` 꼴의 `$ARGUMENTS`

## 원칙

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다. 메서드와 프로퍼티 본문은 `throw new NotImplementedException();` 한 줄이다.
- **씬, 프리팹, 에셋은 만들지 않는다.** 기획 값 에셋이 필요한 테스트가 있으면, 사람이 만들 에셋(자리, 이름, 값)을 보고한다.
- **Red는 「왜 실패했나」가 중요하다.** 실패 이유가 「구현이 없어서」(`NotImplementedException`)여야 Red다. 아래는 Red가 아니다.
  - 컴파일 오류로 테스트가 돌지도 않은 것
  - 테스트 코드가 잘못돼서 실패한 것
  - 구현 없이 처음부터 통과한 것. 아무것도 확인하지 않는 테스트이기 쉽다.
- 시나리오가 승인되지 않았으면(`issue-{N}.md`의 상태가 시나리오 승인 대기) 시작하지 않고 `/test-scenarios {기능} {N}`을 먼저 마치라고 알린다.

## 대상 찾기

`test-scenarios` Skill과 같다.
- `$ARGUMENTS`를 `[기능] 이슈번호`로 읽는다(예: `fever 1`, `attendance 2`). 기능 이름이 먼저 온다.
- 기능 이름 없이 번호만 오면 `docs/features/*/` 폴더가 하나일 때만 그 기능을 쓴다. 여럿이면 어느 기능인지 모호하므로 시작하지 않고 멈춘다. 이유와 있는 기능 폴더 목록을 알리고, `{기능} {N}` 꼴로 다시 불러 달라고 한다.
- `docs/features/{기능}/issue-{N}.md`가 없으면 `/test-scenarios {기능} {N}`을 먼저 하라고 알리고 멈춘다.

## 먼저 읽을 것

- `docs/features/{기능}/issue-{N}.md`의 「1. 시그니처」, 「2. 테스트 시나리오」
- `CLAUDE.md`(코드 규칙, 한국어 주석), `.claude/rules/outgame.md` 또는 `ingame.md`
- 기존 테스트: `Assets/01_Script/Tests/Editor/Upgrade/UpgradeTests.cs`, `Assets/01_Script/Tests/Editor/Currency/CurrencyTests.cs`

## 순서

### 1. 시그니처와 시나리오 읽기

`issue-{N}.md`에서 시그니처, 시나리오, 테스트 파일 자리를 읽는다. 이미 `[x]`인 시나리오는 테스트가 있는지 확인하고 건너뛴다.

### 2. stub 만들기

시그니처대로 빈 껍데기를 만든다. 목적은 테스트가 컴파일되게 하는 것이다.

- 파일 자리와 이름, 클래스·메서드·프로퍼티의 이름과 타입은 시그니처 그대로다.
- **본문은 `throw new NotImplementedException();` 한 줄**이다. 생성자, 메서드, 계산 프로퍼티 모두 같다.
- 본문이 없는 것은 그대로 둔다: 직렬화 필드(`[SerializeField] private`), 그 필드를 그대로 돌려주는 get 프로퍼티(`=> _type`), 상수, enum, 인터페이스, `[CreateAssetMenu]` 같은 특성. 이것들은 구현이 아니라 모양이다.
- 이미 있는 파일에 더할 때는 새 멤버만 stub으로 더하고 기존 코드는 건드리지 않는다.
- 코드 규칙을 지킨다: 클래스 위 한 줄 한국어 주석, `private` 명시, 공백 4칸, 중괄호는 새 줄.
- `MonoBehaviour`(매니저, UI)는 Unity 메서드(`Awake`, `OnAwake`, `Start`, `OnEnable`)를 stub으로 만들지 않는다. `NotImplementedException`을 던지면 씬에서 바로 오류가 난다. 시그니처의 public 메서드만 stub으로 만든다.

### 3. 시나리오를 NUnit 테스트로 바꾸기

시나리오 하나를 테스트 하나로 바꾼다.

- **자리:** `issue-{N}.md`에 적힌 테스트 파일(`Assets/01_Script/Tests/Editor/{기능}/{대상}Tests.cs`)
- **클래스:** 위에 무엇을 확인하는 테스트인지 한 줄 한국어 주석을 단다.
- **이름:** 시나리오의 「조건이면 기대 동작이다」를 밑줄로 이은 한국어 메서드 이름. 기존 테스트처럼 쓴다. 예: `레벨이_0이면_비용은_기본_비용이다`
- **주석:** 메서드 안에 `// 준비:`, `// 실행:`, `// 확인:` 주석을 단다.
- 값만 다른 같은 시나리오는 `[TestCase]`로 묶어도 된다. 그때 시나리오 한 줄이 테스트 여러 개가 된다고 보고한다.
- **예외 확인:** `Assert.Throws<예외 타입>(() => ...)`. 메시지에 담길 내용이 시나리오에 있으면 `Does.Contain`으로 확인한다.
- **기획 값 넣기:** 시그니처에 적힌 방법을 쓴다.
  - 한 줄: `JsonUtility.FromJson<T>(json)`
  - 테이블: `ScriptableObject.CreateInstance<T>()` 뒤 `JsonUtility.FromJsonOverwrite(json, table)`
  - 테스트에서 만든 `ScriptableObject`는 `[TearDown]`에서 `Object.DestroyImmediate`로 지운다.
- **실제 에셋을 읽는 테스트:** `AssetDatabase.LoadAssetAtPath<T>("Assets/07_Data/....asset")`로 읽는다. 에셋이 없으면 `Assert.That(asset, Is.Not.Null, "에셋이 없습니다: 경로")`로 먼저 알리게 한다.
- 매직 넘버는 테스트 클래스 위쪽 `private const`로 둔다.
- 테스트에서 PlayerPrefs를 쓰지 않는다. 저장소를 확인해야 하면 시그니처에 그 방법이 있어야 한다. 없으면 멈추고 묻는다.

### 4. 컴파일하고 EditMode 테스트 돌리기

Unity Editor가 이 프로젝트를 열고 있어야 한다.

```bash
unity recompile --json --no-banner --non-interactive
unity command test run --mode editor --json --no-banner --non-interactive
```

- 컴파일 결과가 `"success": true`가 아니면 오류를 읽고 테스트나 stub을 고친 뒤 다시 돌린다.
- 테스트 결과는 테스트마다 JSON 한 줄이다(`fullName`, `status`, `message`).
- `unity`가 Editor를 찾지 못하면 멈추고, Unity Hub에서 프로젝트를 열어 달라고 알린다.

결과를 이렇게 판단한다.

| 결과 | 판단 | 할 일 |
| --- | --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | Red | 그대로 둔다 |
| 새 테스트가 다른 이유로 실패(널 참조, 잘못된 기대값, 테스트 코드 오류) | Red가 아님 | 테스트를 고친다 |
| 새 테스트가 「에셋이 없습니다」로 실패 | 사람이 에셋을 만들 차례 | 그대로 두고 보고한다 |
| 새 테스트가 처음부터 통과 | 의심 | 왜 통과하는지 알린다(stub이 없는 모양만 확인하는가, 기존 코드가 이미 하는가) |
| 기존 테스트가 실패 | 깨짐 | stub이나 테스트가 기존 코드를 건드렸는지 보고 고친다. 기존 테스트는 모두 통과해야 한다 |

### 5. 보고하기

- **한 줄 결과:** 「새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과」
- **실패 이유별 수:** `NotImplementedException` N개, 에셋이 없어서 N개, 그 밖 N개(있으면 이유)
- **만든 파일:** stub 파일과 테스트 파일
- **시나리오 → 테스트:** 시나리오 수와 테스트 수가 다르면 이유(`[TestCase]`로 나뉨 등)
- **사람이 할 일:** 만들어야 할 에셋이 있으면 자리, 메뉴 경로(Create > …), 넣을 값을 표로 적는다.

### Stop 훅 알림

이 프로젝트에는 `4.Domain` 파일이 바뀌면 EditMode 테스트를 돌려 실패가 있으면 막는 Stop 훅(`.claude/hooks/domain-tests.sh`)이 있다. Red가 끝나면 일부러 만든 실패 때문에 훅이 한 번 막는다. 그때는 테스트를 고치지 않는다. Red에서 만든 실패와 같은 실패라고 답한다. Green에서 모두 통과하면 훅도 통과한다.

## 끝나면

- 다음 단계는 Green이다. 실패하는 테스트를 하나씩 통과시킨다. 이 Skill에서는 하지 않는다.
- 커밋은 사람이 맡길 때만 한다.
