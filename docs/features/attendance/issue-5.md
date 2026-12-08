# 이슈 5. 수령 연출

- 기준 문서: `issues.md` 이슈 5, `prd.md`(맨 위 「정의서와 다른 곳」, ADR-7), `spec-fixed.md` 8장
- 상태: 시그니처 승인(자율) / 시나리오 승인(자율)
- EditMode 완료 조건: 없음. 연출은 화면과 트윈이라 Red · Green을 건너뛰고, 완료 조건은 모두 「4. Play로 확인」에 둔다.

## 1. 시그니처

이슈 5의 「만드는 것」만 다룬다.

앞 이슈에서 만든 것(지금 코드에 있음을 확인했다, 그대로 쓴다):
- 이슈 1: `UI_AttendancePopup`의 `_effects`(`GameObject[]`, 연출 네 개)와 `OnEnable`의 「켜질 때 연출 끄기」(`_effects`를 모두 `SetActive(false)`), `Open`, `Close`(`gameObject.SetActive(false)`)
- 이슈 2: `UI_AttendanceSlot.SetState`(Done이면 `_check` 켬), `UI_AttendancePopup.Refresh()`
- 이슈 3: `ClaimAttendanceUseCase.Execute()`가 `bool`을 돌려준다(성공하면 `true`). 성공하면 그 안에서 `AttendanceManager.TryClaim`이 `OnAttendanceChanged`를 내고, 창의 `HandleAttendanceChanged` → `Refresh`가 받은 칸의 `Check`를 이미 켠 뒤 `Execute`가 돌아온다. 수령 성공 시점은 `UI_AttendancePopup.HandleClaimButtonClicked`에서 `Execute()`가 `true`를 돌려준 때다.
- 이슈 2 · 3: `IReadOnlyAttendance.ClaimedCount`. `Attendance.TryClaim`이 `ClaimedCount = GetTodayDay()`로 바꾸므로, 수령에 성공한 직후의 `ClaimedCount`가 방금 받은 일차(1~7)다.

확인한 것:
- DOTween이 프로젝트에 있다: `Assets/Plugins/Demigiant/DOTween`, `Assets/Resources/DOTweenSettings.asset`(UI 모듈 `uiEnabled: 1`, `DOTweenModuleUI.cs`가 있어 `Image.DOFade`를 쓸 수 있다).
- 연출 네 개(`FxGlow`, `FxRays`, `FxSparkle`, `Confetti`)는 프리팹에서 모두 uGUI `Image` 하나씩을 가진 오브젝트이고, 켜진 채 저장돼 있으며 색의 알파는 1이다.
- 기존 DOTween 사용처: `Assets/01_Script/Ingame/Feedback/ScaleFeedback.cs`(`DOPunchScale` 0.2 / 0.15초 / 진동 5 / 탄성 0.5, 시작 전 `DOKill`과 원래 크기 되돌리기), `Assets/01_Script/Ingame/DamageFloater/DamageFloater.cs`(`Sequence`에 `Insert`로 같은 시작 시각 기준 배치, 나타남 0.2초, 전체 0.8초, 흐려짐 시작 0.4초, `OnComplete`로 정리, `Sequence`를 `IsActive()` 확인 뒤 `Kill`하고 `null`로 비우기).

### 연출 값과 근거

PRD와 spec-fixed 8장은 연출 종류(펀치 스케일, 회전, 페이드)만 정하고 시간 · 크기 값은 정하지 않았다. 값은 기존 DOTween 사용처를 근거로 `[SerializeField]` 기본값으로 정하고, Inspector에서 고칠 수 있게 둔다.

| 값 | 기본값 | 근거 |
| --- | --- | --- |
| 체크 펀치 크기 | 0.2 | `ScaleFeedback._punchScale` |
| 체크 펀치 시간 | 0.15초 | `ScaleFeedback._punchDuration` |
| 체크 펀치 진동 | 5 | `ScaleFeedback._punchVibrato` |
| 체크 펀치 탄성 | 0.5 | `ScaleFeedback._punchElasticity` |
| 연출 전체 시간 | 0.8초 | `DamageFloater._riseDuration`(나타나서 사라지는 연출 한 번의 길이) |
| 나타나는 시간(알파 0 → 1) | 0.2초 | `DamageFloater._popDuration` |
| 사라지기 시작하는 때(알파 1 → 0) | 0.4초 | `DamageFloater._fadeDelay`. 사라지는 시간은 0.8 − 0.4 = 0.4초(`DamageFloater`의 `fadeDuration` 계산과 같다) |
| 광선 회전 각도 | 360도(전체 시간 동안 한 바퀴, `Ease.Linear`) | 「회전」의 가장 작은 한 바퀴. 끝나면 처음 각도와 같아 다시 재생해도 어긋나지 않는다. 이징은 `DamageFloater`의 오름(`Ease.Linear`)과 같다 |

### `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` (이슈 2 코드에 더한다)
```csharp
using DG.Tweening;

// 출석 창의 칸 하나에 일차, 보상 글, 재화 아이콘과 칸 상태(체크, 강조)를 그리고, 받은 칸의 체크를 튀어나오게 하는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    // (이슈 1 · 2 그대로) GoldName, GemName, _dayText, _coinImage, _check, _highlight, SetReward, SetState

    [Header("체크 튀어나옴 (DOPunchScale)")]
    [SerializeField] private float _checkPunchScale = 0.2f;
    [SerializeField] private float _checkPunchDuration = 0.15f;
    [SerializeField] private int _checkPunchVibrato = 5;
    [SerializeField] private float _checkPunchElasticity = 0.5f;

    private Vector3 _checkOriginalScale;

    // 체크의 원래 크기를 기억해 둔다.
    private void Awake();

    // 체크의 이전 트윈을 끊고 원래 크기로 되돌린 뒤 펀치 스케일로 튀어나오게 한다.
    public void PlayCheckPunch();

    // 칸이 꺼지면(창이 꺼지면) 체크의 트윈을 끊고 원래 크기로 되돌린다.
    private void OnDisable();
}
```
- `PlayCheckPunch`: `_check.transform.DOKill()` → `_check.transform.localScale = _checkOriginalScale` → `_check.transform.DOPunchScale(Vector3.one * _checkPunchScale, _checkPunchDuration, _checkPunchVibrato, _checkPunchElasticity)`. `ScaleFeedback.PlayFeedback`과 같은 순서다.
- `OnDisable`: `_check.transform.DOKill()` → `_check.transform.localScale = _checkOriginalScale`. 칸은 창의 자식이라 창이 꺼지면 같이 불린다. 그래서 창이 칸의 트윈을 따로 끄지 않는다.
- 체크를 켜는 일은 하지 않는다. 체크는 이슈 3대로 `Execute` 안에서 `Refresh` → `SetState(Done)`이 이미 켰다.
- 실패하는 경우: 없음. 예외를 던지지 않는다.
- EditMode 테스트 대상이 아니다(트윈과 화면, 이슈 5 완료 조건 「EditMode 없음」).

### `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` (이슈 3 · 4 코드에 더한다)
```csharp
using DG.Tweening;

// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상과 칸 상태, 안내 문구를 그리고, 「보상 수령」 버튼으로 오늘 보상을 받은 뒤 수령 연출을 재생하는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    // (이슈 1~3 그대로) 문구 상수, _slots, _closeButton, _effects, _goldIcon, _gemIcon, _messageText, _claimButton,
    // _claimUseCase, Awake, Start, OnDestroy, Open, Close, Refresh, HandleAttendanceChanged

    [Header("수령 연출")]
    [SerializeField] private RectTransform _raysTransform;   // FxRays
    [SerializeField] private Image[] _fadeImages;             // FxGlow, FxSparkle, Confetti
    [SerializeField] private float _effectDuration = 0.8f;
    [SerializeField] private float _effectFadeInDuration = 0.2f;
    [SerializeField] private float _effectFadeOutDelay = 0.4f;
    [SerializeField] private float _raysRotation = 360f;

    private Sequence _effectSequence;

    // 연출 끄기(StopEffects) → Refresh(). 이슈 1의 「켜질 때 연출 끄기」를 StopEffects로 옮긴다.
    private void OnEnable();

    // 창이 꺼지면 진행 중인 연출 트윈을 끊고 연출을 끈다.
    private void OnDisable();

    // 유스케이스로 수령하고, 성공하면 받은 칸의 체크를 튀어나오게 하고 연출을 재생한다.
    private void HandleClaimButtonClicked();

    // 연출 Sequence를 끊어 비우고, 연출 네 개를 모두 끈다. OnEnable, OnDisable, 연출이 끝날 때 쓴다.
    private void StopEffects();
}
```
- `HandleClaimButtonClicked`(단계):
  1. `_claimUseCase.Execute()`가 `false`면 아무것도 하지 않는다(이슈 3 그대로, 연출 없음).
  2. 받은 일차는 `AttendanceManager.Instance.Get().ClaimedCount`로 읽고, `_slots[day - 1].PlayCheckPunch()`를 부른다.
  3. `StopEffects()`로 이전 연출을 끊는다.
  4. `_effects`를 모두 켠다. `_raysTransform.localRotation`을 처음 각도(`Quaternion.identity`)로, `_fadeImages`의 알파를 0으로 맞춘다.
  5. `_effectSequence = DOTween.Sequence()`에 같은 시작 시각 기준으로 넣는다(`DamageFloater`와 같은 `Insert` 방식):
     - `Insert(0f, _raysTransform.DOLocalRotate(new Vector3(0f, 0f, -_raysRotation), _effectDuration, RotateMode.FastBeyond360).SetEase(Ease.Linear))`
     - 이미지마다 `Insert(0f, image.DOFade(1f, _effectFadeInDuration))`, `Insert(_effectFadeOutDelay, image.DOFade(0f, _effectDuration - _effectFadeOutDelay))`
  6. `_effectSequence.OnComplete(StopEffects)`. 끝나면 연출 네 개가 모두 꺼진다. 칸의 체크는 `SetState`가 켠 그대로 남는다.
  - 연출 재생은 이 메서드 한 곳에서만 쓰므로 따로 나누지 않는다(CLAUDE.md 「재사용할 때만 나눈다」).
- `StopEffects`: `_effectSequence != null && _effectSequence.IsActive()`면 `Kill()`, `_effectSequence = null`(`DamageFloater.KillSequence`와 같은 모양) → `_effects`를 모두 `SetActive(false)`. `OnEnable` · `OnDisable` · `OnComplete` 세 곳에서 쓰므로 나눈다.
- `OnEnable`: `StopEffects()` → `Refresh()`. 이슈 1의 `_effects` 끄기 반복문을 `StopEffects`로 옮긴다. 받을 수 없는 창을 열면 연출을 켜는 곳이 없으므로 연출이 보이지 않는다.
- `OnDisable`: `StopEffects()`. 닫기 버튼(`Close`)이 창을 끄면 불린다. 칸의 체크 트윈은 칸 자신의 `OnDisable`이 끊는다.
- `_effects`(이슈 1, 네 개를 켜고 끄기)는 그대로 두고, 트윈 대상만 `_raysTransform`과 `_fadeImages`로 따로 든다. 연출 오브젝트 네 개를 모두 쓴다(PRD 맨 위 「정의서와 다른 곳」, ADR-7: `FxSparkle` 포함). 페이드는 `FxGlow` · `FxSparkle` · `Confetti`, 회전은 `FxRays`다(issues.md 이슈 5 설명).
- 프리팹 파일은 고치지 않는다(ADR-7). 알파 · 각도는 재생할 때마다 코드가 맞춘다.
- 실패하는 경우: 없음. 예외를 던지지 않는다.
- EditMode 테스트 대상이 아니다(트윈과 화면, Unity 생명주기).

### Unity 에디터 작업
- GameScene의 `UI_AttendancePopup`(씬의 프리팹 인스턴스, 이슈 2 · 3과 같은 자리)에 연결한다.
  - `_raysTransform` ← `FxRays`의 RectTransform
  - `_fadeImages` ← `FxGlow`, `FxSparkle`, `Confetti`의 Image(3개)
- `UI_AttendanceSlot`의 새 필드는 기본값을 쓰므로 연결할 것이 없다.

## 2. 테스트 시나리오

이슈 5는 EditMode 완료 조건이 없다. 연출은 화면과 트윈이라 EditMode 시나리오를 만들지 않는다(test-scenarios 「연출은 시나리오로 만들지 않는다」).

### 정상
- 없음

### 경계
- 없음

### 예외
- 없음

## 3. 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 없음 | - |

## 4. Play로 확인

EditMode로 확인할 수 없어 시나리오로 만들지 않은 완료 조건이다. 구현한 뒤 Play에서 확인한다.

- [ ] Given 받을 수 있는 출석 창, When 「보상 수령」을 누른다, Then 받은 칸의 체크가 튀어나오고, 광선이 돌며, 빛 · 반짝임 · 색종이가 나타났다가 사라진다.
- [ ] Given 받을 수 없는 출석 창(오늘 이미 받음), When 창을 연다, Then 연출이 하나도 보이지 않는다.
- [ ] Given 연출이 재생되는 중, When 닫기 버튼으로 창을 닫았다가 다시 연다, Then 연출이 꺼진 상태로 열리고 Console에 DOTween 경고나 오류가 없다.
- [ ] Given 연출이 끝난 상태, When 창을 본다, Then 칸은 체크로 남고, 연출 오브젝트는 모두 꺼져 있다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 조건 없음 |
| 시나리오 | OK | EditMode 0, Play 4 |
| Red | 건너뜀 | EditMode 조건 없음 |
| Green | 건너뜀 | EditMode 조건 없음 |
| 구현 | OK | 팝업의 수령 연출(광선 회전, 빛·반짝임·색종이 페이드, `OnDisable`에서 Kill과 끄기), 칸의 체크 펀치 스케일. 먼저 연결할 것 2 |
| Play | OK | 연결 2(`_raysTransform`, `_fadeImages`), 통과 4 |
| 검증 | OK | Play 조건 4개 모두 코드 있음, ADR-7과 맞음 |
| Refactor | OK | 고친 것 0, 건너뛴 것 1 |
| 커밋 | OK | 이 커밋 |

### Play 확인 결과

연결: GameScene `UI_AttendancePopup`의 `_raysTransform` → `Window/Slot7/FxRays`, `_fadeImages` → `FxGlow`·`FxSparkle`·`Confetti`. 테스트 계정은 `tdd-loop-5a@test.local`이다. 트윈은 `Time.timeScale`을 늦춰 여러 번 읽어서 확인했고, 확인한 뒤 1로 되돌렸다.

- [x] 수령하면 받은 칸 체크가 1.0→1.2→1.0으로 튀고, 광선이 돌고, 빛·반짝임·색종이가 나타났다가 사라진다
- [x] 오늘 받은 창을 열면 연출이 하나도 보이지 않는다
- [x] 재생 중 닫았다가 다시 열면 연출이 꺼져 있고 DOTween 경고·오류가 없다
- [x] 끝난 뒤 칸은 체크로 남고 연출은 모두 꺼진다

### Play로 확인 (사람이 볼 것)

- [ ] 광선·빛·반짝임은 프리팹 구성대로 `Slot7` 아래에 있어서, 받은 칸과 상관없이 7일차 칸 위치에서 보인다. 문서가 위치를 정하지 않아 그대로 두었다. 의도와 맞는지 눈으로 본다.
