---
paths:
  - "Assets/01_Script/Outgame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 아웃게임 구조

아웃게임 기능(재화, 업그레이드, 앞으로 만들 출석·계정 등)은 모두 아래 구조를 따른다.

## 폴더

- 기능(도메인)마다 `Assets/01_Script/Outgame/<도메인>/` 아래에 계층 번호를 붙인 `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository` 폴더를 둔다. 필요 없는 계층의 폴더는 만들지 않는다.
- 화면 코드(1계층)는 `Assets/01_Script/UI/<도메인>/`에 둔다. 기획 값 에셋은 `Assets/07_Data`에 둔다.

## 다섯 계층

### 1. Presentation (UI)
- 값을 그리고 입력을 받는다. 게임 규칙(살 수 있는지, 얼마를 빼는지)은 넣지 않는다.
- 매니저 이벤트는 `Start`에서 구독하고 `OnDestroy`에서 해제한다. `Update`에서 값을 읽지 않는다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.

### 2. UseCase
- 유저가 하는 일 하나를 처리한다. 매니저 여러 개를 엮는 순서를 정한다.
- 매니저 하나로 끝나는 일에는 만들지 않는다.

### 3. Manager
- 도메인 하나의 상태를 들고 지킨다. `SingletonBehaviour<T>`를 상속하고 `OnAwake`에서 초기화한다.
- 상태는 자기 메서드로만 바꾸고, 바꾼 뒤 저장소에 저장하고 `event Action`으로 알린다.
- UI도, 다른 매니저도 모른다.

### 4. Domain
- 값 객체, 엔티티, 기획 값 테이블, 저장소 약속(인터페이스)을 둔다.
- 저장 방법과 화면을 모른다. 다른 계층을 참조하지 않는다.

### 5. Repository
- Domain의 저장소 약속을 구현해 실제로 저장하고 불러온다. `MonoBehaviour`가 아닌 일반 클래스다.
- 만드는 순서와 규칙은 `add-repository` Skill을 따른다.

## 참조 방향

- 위에서 아래로만 부른다: UI → UseCase → Manager → Domain. Repository는 Domain의 약속을 구현하므로 Domain을 향한다.
- 아래 계층은 위 계층을 모른다. 아래에서 위로 알릴 때는 이벤트만 쓴다.

**예외**
- UI는 그리기 위해 매니저의 읽기 메서드(`Get` 등)와 이벤트를 바로 써도 된다. 상태를 바꾸는 일은 유스케이스(또는 매니저 하나로 끝나는 일이면 그 매니저 메서드)로 한다.
- 매니저는 저장소 구현 클래스 이름을 필드를 만드는 한 줄에만 쓴다. 나머지는 약속 타입으로만 다룬다.
- 인게임 코드는 매니저를 바로 부를 수 있다. 예: `Capybara`가 `CurrencyManager.Add`로 골드를 더한다.

## 구성 요소

### 값 객체 (Domain)
- "값이 무엇인지"로 구분하는 `readonly struct`다. 만든 뒤 바뀌지 않고, 계산하면 새 값을 돌려준다.
- 생성자에서 잘못된 값(음수, NaN, 다른 종류끼리 계산)을 막는다. 예: `Currency`

### 엔티티 (Domain)
- ID(종류 등)로 구분하는 `class`다. 상태는 자기 메서드로만 바꾸고, 만들 때 기획 값을 검증한다.
- 매니저 밖으로는 읽기 전용 인터페이스(`IReadOnly<이름>`)로만 내보낸다. 예: `Upgrade`, `IReadOnlyUpgrade`

### 기획 값 (Domain)
- `ScriptableObject` 테이블로 Inspector에서 넣고, 코드에서는 읽기만 한다(`[SerializeField] private` + get 프로퍼티).
- 플레이하면서 바뀌는 값(레벨 등)은 넣지 않는다.

### 저장소 (Domain + Repository)
- 약속(`I<이름>Repository`)은 Domain에, 구현(`PlayerPrefs<이름>Repository`)은 Repository에 둔다.
- 약속에는 저장 방법(PlayerPrefs, 키)이 나오지 않는다. 값이 없거나 읽을 수 없으면 정해 둔 기본값을 돌려준다.

### 유스케이스 (UseCase)
- `new`로 만드는 일반 클래스다. `CanExecute`는 할 수 있는지만 묻고 값을 바꾸지 않는다. `Execute`는 `CanExecute`를 확인한 뒤 바꾼다.
- 규칙은 유스케이스 한 곳에만 둔다. UI는 버튼을 켤 때 `CanExecute`, 누를 때 `Execute`를 부른다. 예: `PurchaseUpgradeUseCase`
