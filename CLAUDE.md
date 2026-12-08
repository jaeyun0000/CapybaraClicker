# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다.

- Unity 6000.3.22f1, URP 2D Renderer(`Assets/Settings/Renderer2D.asset`).
- 씬은 `Assets/00_Scene`의 `LoginScene`(빌드 0번)과 `GameScene`(빌드 1번) 둘이다. 게임은 `LoginScene`에서 시작한다.
- UI 기준 해상도는 1080×2400이다(HUD의 Canvas Scaler).

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 대미지 플로터와 클릭 이펙트의 오브젝트 풀링, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 피버 모드, 게임 서버 저장
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 회원가입 | Register |
| 로그인 | LogIn |
| 로그아웃 | LogOut |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 `Assets` 아래의 기존 번호 폴더(`00_Scene`, `01_Script`, `02_Prefab`, `03_Sprite`, `04_Animation`, `05_Audio`, `06_Font`, `07_Data`)에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- 프리팹은 `Assets/02_Prefab`의 `Ingame`(Stage, Capybara, Duck, DamageFloater)과 `UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다. 스프라이트도 `Assets/03_Sprite`의 `Ingame`과 `UI`로 나뉜다.
- `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `*.slnx`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고, `.meta` 파일은 에셋과 함께 관리한다.

## GameScene 구성

- Hierarchy는 `--- Sound ---`, `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---` 다섯 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다.
- Main Camera와 Global Light 2D는 묶음 밖에 있다. BGM은 `--- Sound ---` 아래에 있다.
- Stage, Capybara, Duck 프리팹은 `--- Game ---` 아래에, HUD 프리팹은 `--- UI ---` 아래에 있다.
- EventSystem과 InputSystemUIInputModule은 `--- UI ---` 오브젝트에 붙어 있다.
- Capybara 프리팹은 루트에 Box Collider 2D가 있고, 자식 `Visual`에 Sprite Renderer와 Animator가 있다.

## UI

- 제공된 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다(Player Settings의 Active Input Handling이 Input System 전용). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 매니저는 UI를 모른다. 매니저는 데이터가 바뀌면 `event Action`으로 알리기만 하고, UI가 그 이벤트를 구독해서 스스로 갱신한다.
- 함수는 재사용할 때만 나눈다. 재사용하지 않는 코드는 과도하게 추상화하지 않는다. 분리가 필요해도 1~2단계(호출 깊이)까지만 한다.
- 매니저 싱글톤은 SingletonBehaviour<T>를 상속한다. 초기화는 Awake 대신 OnAwake를 재정의해 넣는다.

## 인게임 구조

인게임 코드(`Assets/01_Script/Ingame`)를 만들거나 고치기 전에 `.claude/rules/ingame.md`를 읽고 따른다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
- C# 파일을 만들거나 고친 뒤에는 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌려 통과시킨다.

## 아웃게임 구조

아웃게임 코드(`Assets/01_Script/Outgame`, `Assets/01_Script/UI`)를 만들거나 고치기 전에 `.claude/rules/outgame.md`를 읽고 따른다.
