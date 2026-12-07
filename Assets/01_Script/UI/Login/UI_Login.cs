using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일·비밀번호 입력 칸과 안내 글, 로그인 버튼을 다루는 UI 클래스.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 누름을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void OnLoginButtonClicked()
    {
        // 로그인 처리는 나중에 만든다.
        Debug.Log("Login");
    }
}
