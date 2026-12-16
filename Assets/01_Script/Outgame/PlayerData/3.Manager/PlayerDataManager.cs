using Cysharp.Threading.Tasks;

// 로그인 화면에서 진행 데이터를 서버에서 한 번에 받아 저장소를 만들고, 씬이 바뀌어도 남아 재화·업그레이드 매니저에 같은 저장소를 넘기는 싱글톤 클래스.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;

    // 두 매니저가 쓸 저장소. 타입만 다르고 같은 저장소다. 불러오기 전에는 null이다.
    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;

    protected override void OnAwake()
    {
        // 로그인 화면에서 받은 데이터를 게임 화면까지 들고 간다.
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 데이터를 모두 읽은 뒤에야 저장소를 바꾼다. 실패하면 예외가 그대로 올라간다.
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository();
        await repository.LoadAsync();
        _repository = repository;

        // 골드처럼 모아 두는 변경을 정해 둔 간격마다 보낸다. 이 오브젝트가 사라지면 멈춘다.
        _repository.RunPeriodicSaveAsync(destroyCancellationToken).Forget();
    }
}
