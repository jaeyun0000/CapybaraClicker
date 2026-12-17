using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 서버의 /auth API로 가입과 로그인을 하는 인증 서비스.
public class ServerAuthService : IAuthService
{
    private const string RegisterPath = "/auth/register";
    private const string LogInPath = "/auth/login";

    public async UniTask<AuthResult> Register(Account account)
    {
        // 이메일과 비밀번호를 JSON으로 만들어 가입 API에 보낸다.
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync(RegisterPath, json);

        // 가입이 400이면 이미 가입한 이메일이다.
        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        // 그 밖의 실패는 이유 없이 실패로 돌려준다.
        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        // 가입한 계정으로 바로 로그인까지 한다.
        return await LogIn(account);
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        // 이메일과 비밀번호를 JSON으로 만들어 로그인 API에 보낸다.
        string json = JsonUtility.ToJson(new AccountRequest(account.Email, account.Password));
        ServerResponse response = await ServerApi.PostAsync(LogInPath, json);

        // 로그인이 401이면 비밀번호가 틀린 것이다. 유스케이스가 가입을 먼저 해 보므로 이메일은 이미 있다.
        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.WrongPassword);
        }

        // 그 밖의 실패는 이유 없이 실패로 돌려준다.
        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        // 응답에서 이메일과 토큰을 읽는다. 둘 중 하나라도 없으면 로그인 실패로 본다.
        LoginResponse login = JsonUtility.FromJson<LoginResponse>(response.Body);
        if (login == null || string.IsNullOrEmpty(login.email) || string.IsNullOrEmpty(login.access_token))
        {
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null, login.email, login.access_token);
    }

    public void LogOut()
    {
        // 로그인한 이메일은 AccountManager가 비운다. 서버에 알릴 것은 아직 없다.
    }
}
