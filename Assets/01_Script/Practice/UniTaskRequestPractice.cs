using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 인터넷 주소에서 받은 글자를 UniTask로 돌려받는 연습 스크립트
public class UniTaskRequestPractice : MonoBehaviour
{
    [SerializeField] private string _url = "https://www.google.com/humans.txt";

    private async void Start()
    {
        // 받은 글자가 올 때까지 기다렸다가 변수에 받는다
        string text = await GetTextAsync(_url);
        Debug.Log($"받은 글자: {text}");
    }

    // 주소로 GET 요청을 보내고, 받은 본문을 글자로 돌려준다
    private async UniTask<string> GetTextAsync(string url)
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);

        // 요청을 보내고 응답이 올 때까지 기다린다
        await request.SendWebRequest();

        return request.downloadHandler.text;
    }
}
