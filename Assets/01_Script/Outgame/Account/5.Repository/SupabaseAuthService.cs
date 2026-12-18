using System.Net.Http;
using Cysharp.Threading.Tasks;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using UnityEngine;

// 게임 서버를 거치지 않고 Supabase Auth에 바로 가입과 로그인을 하는 인증 서비스.
// 로그인한 세션은 SupabaseApi의 클라이언트에 남아, 진행 데이터 저장소가 같은 세션으로 표를 읽고 쓴다.
public class SupabaseAuthService : IAuthService
{
    public async UniTask<AuthResult> Register(Account account)
    {
        Supabase.Client client = await SupabaseApi.GetClientAsync();

        // Supabase Auth에 이메일과 비밀번호로 가입한다.
        try
        {
            await client.Auth.SignUpAsync(Constants.SignUpType.Email, account.Email, account.Password);
        }
        catch (GotrueException exception)
        {
            // 이미 가입한 이메일이면 그 이유로 실패를 돌려준다.
            if (exception.Reason == FailureHint.Reason.UserAlreadyRegistered || exception.ErrorCode == "user_already_exists")
            {
                return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
            }

            // 그 밖의 실패는 이유 없이 실패로 돌려준다.
            Debug.LogError($"Supabase 가입에 실패했습니다: {exception.StatusCode} {exception.ErrorCode}");
            return new AuthResult(false, null);
        }
        catch (HttpRequestException exception)
        {
            // Supabase에 닿지 못했다.
            Debug.LogError($"Supabase에 닿지 못했습니다: {exception.Message}");
            return new AuthResult(false, null);
        }

        // 가입한 계정으로 바로 로그인까지 한다.
        return await LogIn(account);
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        Supabase.Client client = await SupabaseApi.GetClientAsync();

        // Supabase Auth에 이메일과 비밀번호로 로그인해 세션을 받는다.
        Session session;
        try
        {
            session = await client.Auth.SignIn(account.Email, account.Password);
        }
        catch (GotrueException exception)
        {
            // 로그인이 400이면 비밀번호가 틀린 것이다. 유스케이스가 가입을 먼저 해 보므로 이메일은 이미 있다.
            if (exception.StatusCode == 400)
            {
                return new AuthResult(false, AuthFailReason.WrongPassword);
            }

            Debug.LogError($"Supabase 로그인에 실패했습니다: {exception.StatusCode} {exception.ErrorCode}");
            return new AuthResult(false, null);
        }
        catch (HttpRequestException exception)
        {
            Debug.LogError($"Supabase에 닿지 못했습니다: {exception.Message}");
            return new AuthResult(false, null);
        }

        // 세션에서 이메일과 토큰을 읽는다. 둘 중 하나라도 없으면 로그인 실패로 본다.
        if (session == null || session.User == null || string.IsNullOrEmpty(session.User.Email) || string.IsNullOrEmpty(session.AccessToken))
        {
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null, session.User.Email, session.AccessToken);
    }

    public void LogOut()
    {
        // 클라이언트에 남은 세션을 지운다. 기다리지 않는다.
        SupabaseApi.GetClientAsync().ContinueWith(client => client.Auth.SignOut()).Forget();
    }
}
