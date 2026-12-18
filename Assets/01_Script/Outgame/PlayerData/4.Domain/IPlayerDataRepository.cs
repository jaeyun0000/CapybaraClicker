using System.Threading;
using Cysharp.Threading.Tasks;

// 재화와 업그레이드 진행 데이터를 한 번에 불러오고, 바뀐 값을 알맞은 때에 저장하는 저장소의 약속.
public interface IPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 진행 데이터를 불러온다. 저장한 적이 없으면 빈 데이터(모든 재화 0, 모든 업그레이드 0레벨)로 시작한다.
    // 끝내 불러오지 못하면 InvalidOperationException을 던진다.
    UniTask LoadAsync(CancellationToken cancellationToken);

    // 취소될 때까지 바뀐 값을 알맞은 때에 저장한다.
    UniTaskVoid RunAutoSaveAsync(CancellationToken cancellationToken);

    // 모아 둔 변경이 있으면 바로 저장한다.
    void SaveNow();
}
