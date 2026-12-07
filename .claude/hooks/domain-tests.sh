#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 변경에 Assets/01_Script 아래 4.Domain 파일이 있으면
# Unity를 다시 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 끝내 Claude가 멈추지 못하게 한다.
# jq 같은 별도 설치 도구 없이 bash, git, grep, sed만 쓴다.

set -u

FAIL_NOTICE="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."

# 1. 훅 입력(JSON)을 읽는다. stop_hook_active가 true면 같은 실패로 계속 막히지 않게 바로 끝낸다.
input="$(cat)"
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 2. 프로젝트 루트로 이동한다.
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 3. 커밋하지 않은 변경(새 파일 포함)에 Assets/01_Script 아래 4.Domain 파일이 없으면 아무것도 하지 않는다.
domain_changes="$(git status --porcelain --untracked-files=all 2>/dev/null | grep -E 'Assets/01_Script/.*/4\.Domain/' || true)"
if [ -z "$domain_changes" ]; then
    exit 0
fi

# 4. unity CLI가 없으면 검사할 수 없으므로 알리고 막지 않는다.
if ! command -v unity >/dev/null 2>&1; then
    echo "[domain-tests] unity CLI를 찾지 못해 EditMode 테스트를 건너뜁니다." >&2
    exit 0
fi

# 5. 실행 중인 Editor의 스크립트를 다시 컴파일한다.
compile_output="$(unity recompile --json --no-banner --non-interactive 2>&1)"
if printf '%s' "$compile_output" | grep -Eq '"(failed|compilationFailed)"[[:space:]]*:[[:space:]]*true'; then
    {
        echo "[domain-tests] 4.Domain 변경 뒤 컴파일 오류가 있습니다."
        printf '%s\n' "$compile_output" | grep -E '"(message|file|line)"' | sed -E 's/^[[:space:]]+//'
        echo "$FAIL_NOTICE"
    } >&2
    exit 2
fi
if ! printf '%s' "$compile_output" | grep -Eq '"success"[[:space:]]*:[[:space:]]*true'; then
    # Editor가 꺼져 있는 등 컴파일 결과를 받지 못하면 알리고 막지 않는다.
    echo "[domain-tests] Unity Editor에서 컴파일 결과를 받지 못해 EditMode 테스트를 건너뜁니다." >&2
    exit 0
fi

# 6. EditMode 테스트를 돌린다. 결과는 테스트마다 JSON 한 줄이다.
test_output="$(unity command test run --mode editor --json --no-banner --non-interactive 2>&1)"
if ! printf '%s' "$test_output" | grep -q '"fullName"'; then
    echo "[domain-tests] Unity Editor에서 테스트 결과를 받지 못해 EditMode 테스트를 건너뜁니다." >&2
    exit 0
fi

# 7. 실패한 테스트가 있으면 이름과 메시지를 적고 종료 코드 2로 끝낸다.
failed_lines="$(printf '%s\n' "$test_output" | grep -E '"status"[[:space:]]*:[[:space:]]*"Failed"' || true)"
if [ -n "$failed_lines" ]; then
    {
        echo "[domain-tests] 4.Domain 변경 뒤 실패한 EditMode 테스트가 있습니다."
        printf '%s\n' "$failed_lines" | while IFS= read -r line; do
            name="$(printf '%s' "$line" | sed -E 's/.*"fullName"[[:space:]]*:[[:space:]]*"([^"]*)".*/\1/')"
            message="$(printf '%s' "$line" | sed -nE 's/.*"message"[[:space:]]*:[[:space:]]*"(([^"\\]|\\.)*)".*/\1/p')"
            echo "- ${name}: ${message:-(메시지 없음)}"
        done
        echo "$FAIL_NOTICE"
    } >&2
    exit 2
fi

# 8. 모두 통과했으면 그대로 끝낸다.
exit 0
