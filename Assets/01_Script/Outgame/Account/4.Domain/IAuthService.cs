public interface IAuthService
{
    // 로그인
    AuthResult SignIn(Account account);

    // 회원가입
    AuthResult SignUp(Account account);

    // 로그아웃
    void SignOut();
}