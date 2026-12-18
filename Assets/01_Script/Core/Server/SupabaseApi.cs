using Cysharp.Threading.Tasks;
using Supabase;

// 게임에서 Supabase에 바로 붙는 클라이언트를 하나만 만들어 나눠 주는 정적 클래스.
// 공개 키(publishable key)는 게임에 넣어도 되는 키다. 누가 무엇을 읽고 쓰는지는 표의 RLS 규칙이 막는다.
// 비밀 키(secret key)는 RLS를 건너뛰므로 절대 여기에 넣지 않는다.
public static class SupabaseApi
{
    private const string Url = "https://gscbloxsnuovbbyvdobo.supabase.co";
    private const string PublishableKey = "sb_publishable_1jrdoH_-hzEmcmzu3YLsHg_82U7jts2";

    // 로그인한 세션을 들고 있는 클라이언트. 처음 부를 때 만든다.
    private static Client _client;

    public static async UniTask<Client> GetClientAsync()
    {
        // 이미 만들었으면 그대로 쓴다. 로그인한 세션도 이 클라이언트에 남아 있다.
        if (_client != null)
        {
            return _client;
        }

        // 실시간 연결과 토큰 자동 갱신은 쓰지 않는다.
        SupabaseOptions options = new SupabaseOptions
        {
            AutoConnectRealtime = false,
            AutoRefreshToken = false,
        };

        // 클라이언트를 만들고 준비를 마친 뒤에 들고 있는다.
        Client client = new Client(Url, PublishableKey, options);
        await client.InitializeAsync();
        _client = client;
        return _client;
    }
}
