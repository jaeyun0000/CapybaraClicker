using Cysharp.Threading.Tasks;

// 로그인한 뒤 GameScene을 열기 전에, 진행 데이터와 업그레이드 기획 값을 서버에서 함께 받는 유스케이스.
public class LoadGameDataUseCase
{
    public bool CanExecute()
    {
        // 진행 데이터 매니저가 있고 로그인했을 때만 받을 수 있다. 기획 값 매니저는 없으면 SO를 쓰므로 묻지 않는다.
        return PlayerDataManager.Instance != null
            && AccountManager.Instance != null
            && AccountManager.Instance.IsLoggedIn;
    }

    public async UniTask Execute()
    {
        // 받을 수 없는 상태면 아무것도 하지 않는다.
        if (!CanExecute())
        {
            return;
        }

        // 두 요청을 함께 보내고 둘 다 끝날 때까지 기다린다.
        // 진행 데이터를 끝내 받지 못하면 예외가 그대로 올라가고, 기획 값은 받지 못해도 SO로 대신하므로 예외를 내지 않는다.
        UniTask specTask = UpgradeSpecManager.Instance != null ? UpgradeSpecManager.Instance.LoadAsync() : UniTask.CompletedTask;
        await UniTask.WhenAll(PlayerDataManager.Instance.LoadAsync(), specTask);
    }
}
