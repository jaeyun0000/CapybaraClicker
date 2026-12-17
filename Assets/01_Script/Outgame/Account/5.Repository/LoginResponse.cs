using System;

// 로그인 응답 본문을 읽을 틀. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class LoginResponse
{
    public string email;
    public string access_token;
}
