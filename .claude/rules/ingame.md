---
paths:
  - "Assets/01_Script/Ingame/**/*.cs"
---

# 인게임 구조

- 대미지는 모두 `Capybara.Hit(ClickInfo)` 한 곳으로 들어간다. 입력을 받는 클래스는 `ClickInfo`를 만들어 `Hit`에 넘기기만 하고, 골드를 직접 바꾸거나 연출을 직접 부르지 않는다.
- 클릭 파워와 자동 파워는 `UpgradeManager`의 `ClickPower`, `AutoPower`에서 읽는다. 인게임에서 파워를 계산하거나 저장하지 않는다.
- 인게임에서 아웃게임 값을 바꿀 때는 매니저 메서드만 부른다(예: `Capybara`가 `CurrencyManager.Add`). 아웃게임 구조는 `outgame.md`를 따른다.
- 새 연출을 추가할 때는 `IFeedback` 구현 컴포넌트를 더하고 `Capybara`, `FeedbackContainer`, `IFeedback`을 고치지 않는다. 순서는 `add-feedback` Skill을 따른다.
- 칠 때마다 생기는 연출 오브젝트(대미지 숫자, 클릭 이펙트)는 `ObjectPool`로 재사용한다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
- 화면을 눌러 인게임 오브젝트를 치는 입력 처리는 누른 자리가 UI 위인지 `EventSystem` 레이캐스트로 먼저 보고, UI 위이면 무시한다(창 뒤로 클릭이 새지 않게).
