using Cysharp.Threading.Tasks;

// 로그인 화면에서 진행 데이터를 한 번에 받아 저장소를 만들고, 씬이 바뀌어도 남아 재화·업그레이드 매니저에 같은 저장소를 넘기는 싱글톤 클래스.
// 앱이 뒤로 가거나 꺼질 때는 모아 둔 변경을 바로 보낸다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private IPlayerDataRepository _repository;

    // 두 매니저가 쓸 저장소. 타입만 다르고 같은 저장소다. 불러오기 전에는 null이다.
    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        // 로그인 화면에서 받은 데이터를 게임 화면까지 들고 간다.
        DontDestroyOnLoad(gameObject);
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 앱이 뒤로 가면 다시 돌아온다는 보장이 없으므로 모아 둔 변경을 바로 보낸다.
        if (isPaused)
        {
            _repository?.SaveNow();
        }
    }

    private void OnApplicationQuit()
    {
        // 앱이 꺼지기 전에 모아 둔 변경을 보내 본다.
        _repository?.SaveNow();
    }

    public async UniTask LoadAsync()
    {
        // 로그인한 계정의 토큰으로 게임 서버(FastAPI)를 거치는 저장소를 만든다. 바로 붙으려면 SupabasePlayerDataRepository로 바꾼다.
        string token = AccountManager.Instance.AccessToken;
        IPlayerDataRepository repository = new ServerPlayerDataRepository(token);

        // 데이터를 모두 읽은 뒤에야 저장소를 바꾼다. 몇 번 다시 시도해도 실패하면 예외가 그대로 올라간다.
        await repository.LoadAsync(destroyCancellationToken);
        _repository = repository;

        // 바뀐 값을 알맞은 때에 보내는 자동 저장을 시작한다. 이 오브젝트가 사라지면 멈춘다.
        _repository.RunAutoSaveAsync(destroyCancellationToken).Forget();
    }
}
