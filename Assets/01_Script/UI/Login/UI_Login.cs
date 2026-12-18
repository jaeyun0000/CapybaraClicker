using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력과 로그인 버튼을 받고, 성공하면 로딩 화면을 보이며 GameScene을 여는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    // Unity는 씬 불러오기를 0.9까지 진행한 뒤 활성화하므로 이 값으로 나눠 0~1로 맞춘다.
    private const float LoadProgressMax = 0.9f;

    private const string LoadingDataMessage = "진행 데이터를 불러오는 중입니다...";
    private const string LoadFailMessage = "서버에 연결하지 못했습니다. 다시 눌러 주세요.";

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    private bool _isLoading;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 화면을 보이고 로딩 화면은 숨긴다.
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 누름을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸에 글자를 칠 때마다 검사하도록 구독한다.
        _emailInputField.onValueChanged.AddListener(OnInputChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputChanged);

        // 시작할 때 지금 글자로 안내 글과 버튼을 한 번 맞춘다.
        RefreshValidation();
    }

    private void OnDestroy()
    {
        // 로그인 버튼 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 이메일 칸 구독을 해제한다.
        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputChanged);
        }

        // 비밀번호 칸 구독을 해제한다.
        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 어느 칸이 바뀌든 두 칸을 다시 검사한다.
        RefreshValidation();
    }

    private void RefreshValidation()
    {
        // 두 칸의 지금 글자를 읽는다.
        string email = _emailInputField.text;
        string password = _passwordInputField.text;

        // 글자를 친 칸만 명세에 물어 틀린 곳의 안내문을 고른다(이메일을 먼저 본다).
        if (!string.IsNullOrEmpty(email) && !_emailSpecification.IsSatisfiedBy(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!string.IsNullOrEmpty(password) && !_passwordSpecification.IsSatisfiedBy(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 불러오는 중이 아니고 유스케이스가 할 수 있다고 할 때만 버튼을 누를 수 있게 한다.
        _loginButton.interactable = !_isLoading && _logInOrRegisterUseCase.CanExecute(email, password);
    }

    private async void OnLoginButtonClicked()
    {
        // 이미 답을 기다리거나 GameScene을 불러오는 중이면 다시 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸이 명세를 지키지 않으면 하지 않는다.
        if (!_logInOrRegisterUseCase.CanExecute(_emailInputField.text, _passwordInputField.text))
        {
            return;
        }

        // 답을 기다리는 동안 버튼과 입력 칸을 모두 막아 다른 것을 누르지 못하게 한다.
        SetLoading(true);

        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인을 하고, 답을 기다린다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);

        // 기다리는 사이 Play를 멈추거나 씬이 바뀌어 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 실패하면 버튼과 입력 칸을 다시 켜고 이유를 안내 글에 보여 준다.
        if (!result.IsSuccess)
        {
            SetLoading(false);
            _messageText.text = ToFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 Console에 남기고, 데이터를 불러오는 중이라고 안내한다.
        Debug.Log($"로그인 성공! {AccountManager.Instance.Email}");
        _messageText.text = LoadingDataMessage;

        // GameScene의 매니저들이 바로 읽을 수 있게, 씬을 열기 전에 진행 데이터와 업그레이드 기획 값을 서버에서 함께 받는다.
        try
        {
            await new LoadGameDataUseCase().Execute();
        }
        catch (InvalidOperationException exception)
        {
            // 여러 번 다시 시도해도 받지 못하면 GameScene을 열지 않는다.
            Debug.LogWarning(exception.Message);
            if (this == null)
            {
                return;
            }

            // 앱을 끄는 대신 버튼과 입력 칸을 다시 켜고, 잠시 뒤 다시 눌러 보라고 안내한다.
            SetLoading(false);
            _messageText.text = LoadFailMessage;
            return;
        }

        // 기다리는 사이 화면이 사라졌으면 더 하지 않는다.
        if (this == null)
        {
            return;
        }

        // 로딩 화면을 보이며 GameScene을 불러온다.
        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중임을 표시하고 버튼과 입력 칸을 막아 두 번 불러오지 않게 한다.
        SetLoading(true);

        // 로그인 화면을 끄고 로딩 화면을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // 진행률을 0으로 맞춘다.
        SetProgress(0f);

        // GameScene을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 그린다.
        while (!operation.isDone)
        {
            SetProgress(Mathf.Clamp01(operation.progress / LoadProgressMax));
            yield return null;
        }
    }

    private void SetLoading(bool isLoading)
    {
        // 기다리는 중인지 적고, 그동안 입력 칸을 막는다.
        _isLoading = isLoading;
        _emailInputField.interactable = !isLoading;
        _passwordInputField.interactable = !isLoading;

        // 기다리는 중이면 버튼을 끄고, 끝났으면 지금 글자가 명세를 지킬 때만 켠다.
        _loginButton.interactable = !isLoading && _logInOrRegisterUseCase.CanExecute(_emailInputField.text, _passwordInputField.text);
    }

    private void SetProgress(float progress)
    {
        // 슬라이더와 「72%」 같은 글자에 진행률을 그린다.
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string ToFailMessage(AuthFailReason? reason)
    {
        // 실패 이유마다 화면에 보일 한국어 글을 고른다.
        switch (reason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
