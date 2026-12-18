using Cysharp.Threading.Tasks;

// 인증 서비스로 가입과 로그인을 맡기고, 로그인한 계정의 이메일과 서버가 준 토큰을 들고 있는 싱글톤 클래스.
public class AccountManager : SingletonBehaviour<AccountManager>
{
    // 가입과 로그인을 맡는 인증 서비스.
    private IAuthService _authService;

    // 로그인한 계정의 이메일. 로그인 전에는 null이다.
    public string Email { get; private set; }

    // 서버가 로그인할 때 준 토큰. 서버에 요청할 때 함께 보낸다. 로그인 전에는 null이다.
    public string AccessToken { get; private set; }

    // 토큰을 들고 있는지만 본다. 토큰이 맞는지는 요청을 받은 서버가 확인한다.
    public bool IsLoggedIn => !string.IsNullOrEmpty(AccessToken);

    protected override void Awake()
    {
        // 싱글톤 등록을 먼저 마친다.
        base.Awake();

        DontDestroyOnLoad(gameObject);

        // 인증 서비스를 만든다. 게임 서버(FastAPI)를 거쳐 가입하고 로그인한다. 바로 붙으려면 SupabaseAuthService로 바꾼다.
        _authService = new ServerAuthService();
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 인증 서비스에 로그인을 맡기고 답을 기다린다.
        AuthResult result = await _authService.LogIn(account);

        // 결과의 이메일과 토큰을 그대로 들고 있는다. 실패하면 둘 다 null이다.
        Email = result.Email;
        AccessToken = result.AccessToken;

        // 결과를 그대로 돌려준다.
        return result;
    }

    public async UniTask<AuthResult> Register(Account account)
    {
        // 인증 서비스에 가입을 맡기고 답을 기다린다.
        AuthResult result = await _authService.Register(account);

        // 결과의 이메일과 토큰을 그대로 들고 있는다. 실패하면 둘 다 null이다.
        Email = result.Email;
        AccessToken = result.AccessToken;

        // 결과를 그대로 돌려준다.
        return result;
    }

    public void LogOut()
    {
        // 인증 서비스에 로그아웃을 맡긴다.
        _authService.LogOut();

        // 들고 있던 이메일과 토큰을 비운다.
        Email = null;
        AccessToken = null;
    }
}