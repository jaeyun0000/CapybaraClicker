// 가입·로그인 결과. 성공하면 이메일과 서버가 준 토큰을, 실패하면 이유를 담는다.
public class AuthResult
{
    public bool IsSuccess { get; }
    public AuthFailReason? FailReason { get; }
    public string Email { get; }
    public string AccessToken { get; }

    public AuthResult(bool isSuccess, AuthFailReason? failReason,
        string email = null, string accessToken = null)
    {
        IsSuccess = isSuccess;
        FailReason = failReason;
        Email = email;
        AccessToken = accessToken;
    }
}
