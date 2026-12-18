using Cysharp.Threading.Tasks;

// 게임 서버의 /player API로 진행 데이터를 읽고 쓰는 저장소.
// 요청마다 로그인한 계정의 토큰을 함께 보내, 서버가 그 계정의 데이터만 읽고 쓰게 한다.
public class ServerPlayerDataRepository : PlayerDataRepositoryBase
{
    private const string PlayerPath = "/player";

    // 로그인할 때 서버가 준 토큰. 서버는 이 토큰으로 누구의 데이터인지 찾는다.
    private readonly string _accessToken;

    public ServerPlayerDataRepository(string accessToken)
    {
        // 요청마다 보낼 토큰을 들고 있는다.
        _accessToken = accessToken;
    }

    protected override UniTask<ServerResponse> ReadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        return ServerApi.GetAsync(PlayerPath, _accessToken);
    }

    protected override UniTask<ServerResponse> WriteAsync(string json)
    {
        // 진행 데이터 전체를 서버에 보낸다.
        return ServerApi.PostAsync(PlayerPath, json, _accessToken);
    }
}
