using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에 요청을 보내고 응답을 돌려주는 정적 클래스. 서버를 부르는 코드는 모두 이곳을 거친다
public static class ServerApi
{
    // 내 컴퓨터에서 켠 게임 서버의 주소
    private const string BaseUrl = "http://127.0.0.1:8000";

    // GetAsync("/tables/attendance_reward")
    // GetAsync("/add?number1=1&number2=2")
    // GetAsync("/player", accessToken) → 로그인한 계정의 토큰을 함께 보낸다
    public static async UniTask<ServerResponse> GetAsync(string path, string accessToken = null)
    {
        // 주소로 GET 요청을 만든다. using이 끝나면 요청이 잡고 있던 메모리를 돌려준다
        using (UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path))
        {
            // 토큰을 받았으면 누가 보낸 요청인지 알 수 있게 헤더에 담는다. 헤더는 보내기 전에 넣어야 하고, Bearer 뒤에 공백 한 칸을 둔다
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            try
            {
                // 요청을 보내고 답이 올 때까지 기다린다. 그동안 게임은 멈추지 않는다
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException exception)
            {
                // 실패 상태 코드(404 등)를 받거나 서버에 닿지 못하면 예외가 난다
                Debug.LogError($"서버 요청에 실패했습니다: {path}, {exception.Error}");
            }

            // 성공이든 실패든 상태 코드와 본문을 돌려준다. 서버에 닿지 못했으면 상태 코드가 0이다
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    // GetAsync("/add", parameters) → /add?number1=1&number2=2
    public static UniTask<ServerResponse> GetAsync(
        string path, Dictionary<string, string> parameters, string accessToken = null)
    {
        foreach (KeyValuePair<string, string> pair in parameters)
        {
            // 첫 값 앞에는 ?를 붙이고, 그다음부터는 &로 잇는다
            string separator = path.Contains("?") ? "&" : "?";
            string key = UnityWebRequest.EscapeURL(pair.Key);
            string value = UnityWebRequest.EscapeURL(pair.Value);
            path += $"{separator}{key}={value}";
        }

        // 완성한 주소로 위의 GetAsync를 부른다
        return GetAsync(path, accessToken);
    }

    // JSON 본문을 실어 POST 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다. 토큰을 넘기면 헤더에 담는다
    public static async UniTask<ServerResponse> PostAsync(string path, string json, string accessToken = null)
    {
        // 셋째 값은 본문이 JSON이라는 표시다
        using (UnityWebRequest request = UnityWebRequest.Post(BaseUrl + path, json, "application/json"))
        {
            // 토큰을 받았으면 누가 보낸 요청인지 알 수 있게 헤더에 담는다. 헤더는 보내기 전에 넣어야 하고, Bearer 뒤에 공백 한 칸을 둔다
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.SetRequestHeader("Authorization", "Bearer " + accessToken);
            }

            try
            {
                // 요청을 보내고 답이 올 때까지 기다린다
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException exception)
            {
                // 실패 상태 코드(400, 401 등)를 받거나 서버에 닿지 못하면 예외가 난다
                Debug.LogError($"서버 요청에 실패했습니다: {path}, {exception.Error}");
            }

            // 성공이든 실패든 상태 코드와 본문을 돌려준다. 서버에 닿지 못했으면 상태 코드가 0이다
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}
