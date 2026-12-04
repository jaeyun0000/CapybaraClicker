using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 기획 테이블과 저장된 레벨로 종류마다 Upgrade를 만들어 들고, 레벨이 오르면 저장하고 이벤트로 알리는 매니저.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    private IUpgradeRepository _repository;

    public event Action<Upgrade> OnUpgradeChanged;

    protected override void OnAwake()
    {
        // 레벨을 읽고 쓸 저장소를 정한다.
        _repository = new PlayerPrefsUpgradeRepository();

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

        // 줄마다 저장된 레벨로 Upgrade를 만든다. 기획에서 최대 레벨을 줄였으면 최대 레벨에 맞춘다.
        foreach (UpgradeSpec spec in _specTable.Specs)
        {
            int level = Mathf.Min(_repository.Load(spec.Type), spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }
    }

    public Upgrade Get(UpgradeType type)
    {
        // 종류로 Upgrade를 찾아 돌려준다.
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 레벨을 올리지 못했으면(최대 레벨) 알리지 않는다.
        Upgrade upgrade = Get(type);
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 오른 레벨을 저장한다.
        _repository.Save(upgrade);

        // 레벨이 올랐음을 알린다.
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }
}
