using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 기획 테이블과 로그인한 계정의 저장된 레벨로 종류마다 Upgrade를 만들어 들고, 레벨이 오르면 저장하고 이벤트로 알리며, 산 업그레이드로 파워를 계산하는 매니저.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    private IUpgradeRepository _repository;

    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    protected override void OnAwake()
    {
        // 로그인한 계정의 이메일을 읽는다.
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;

        // 로그인했으면 로그인 화면에서 서버로부터 받아 둔 진행 데이터 저장소를 쓴다.
        if (email != null)
        {
            _repository = PlayerDataManager.Instance.UpgradeRepository;
        }

        // 테이블이 연결되지 않았으면 업그레이드를 만들 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException($"{name}: UpgradeSpecTableSO가 연결되지 않았습니다.");
        }

        // 종류마다 테이블에 몇 번 나오는지 센다.
        Dictionary<UpgradeType, int> counts = new Dictionary<UpgradeType, int>();
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            counts.TryGetValue(spec.Type, out int count);
            counts[spec.Type] = count + 1;
        }

        // 빠진 종류와 겹친 종류를 모은다.
        List<string> missing = new List<string>();
        List<string> duplicated = new List<string>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            counts.TryGetValue(type, out int count);
            if (count == 0)
            {
                missing.Add(type.ToString());
            }
            else if (count > 1)
            {
                duplicated.Add($"{type}({count}번)");
            }
        }

        // 다섯 종류가 한 번씩 있지 않으면 무엇이 문제인지 적어 알린다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"{_specTable.name}: 업그레이드 종류마다 한 줄씩 있어야 합니다. " +
                $"빠짐: [{string.Join(", ", missing)}], 겹침: [{string.Join(", ", duplicated)}]");
        }

        // 줄마다 저장된 레벨로 Upgrade를 만든다. 기획에서 최대 레벨을 줄였으면 최대 레벨에 맞추고, 로그인 전이면 0으로 둔다.
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int level = _repository == null ? 0 : Mathf.Min(_repository.Load(spec.Type), spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }

        // 로그인하지 않았으면 경고를 남기고 LoginScene을 연다.
        if (_repository == null)
        {
            Debug.LogWarning($"{name}: 로그인한 계정이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
        }
    }

    // 클릭 파워 = (1 + 귤 간식 효과) × (1 + 온천 힐링 효과 / 100) × (1 + 황금 카피바라 효과 / 100)
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 자동 파워 = (1 + 오리 친구 효과) × (1 + 카피바라 모자 효과 / 100) × (1 + 황금 카피바라 효과 / 100)
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류로 업그레이드를 찾아 읽기 전용으로 돌려준다.
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 레벨을 올리지 못했으면(최대 레벨) 알리지 않는다. 레벨을 올리는 곳은 여기 한 곳이다.
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장한다(로그인 전이라 저장소가 없으면 저장하지 않는다).
        _repository?.Save(upgrade);

        // 레벨이 올랐음을 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
