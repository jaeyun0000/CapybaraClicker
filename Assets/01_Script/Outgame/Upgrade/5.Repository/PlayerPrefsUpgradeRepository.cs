using UnityEngine;

// 업그레이드 레벨을 계정(이메일)마다 PlayerPrefs에 정수로 저장하고 읽는 일반 클래스.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    // 모든 키 앞에 붙여 계정마다 칸을 나누는 이메일.
    private readonly string _email;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 칸인지 정할 수 없다.
        if (string.IsNullOrEmpty(email))
        {
            throw new System.ArgumentException("이메일이 비어 있습니다.", nameof(email));
        }

        _email = email;
    }

    public int Load(UpgradeType type)
    {
        // 업그레이드 종류의 키를 만든다.
        string key = GetKey(type);

        // 저장된 값이 없으면 0을 돌려준다.
        if (!PlayerPrefs.HasKey(key))
        {
            return 0;
        }

        // 정수로 읽고, 레벨로 쓸 수 없는 음수면 0을 돌려준다.
        int level = PlayerPrefs.GetInt(key, 0);
        return level < 0 ? 0 : level;
    }

    public void Save(Upgrade upgrade)
    {
        // 업그레이드 종류의 키를 만든다.
        string key = GetKey(upgrade.Type);

        // 지금 레벨을 정수로 저장한다. 정수라서 문화권에 따라 글자가 달라지지 않는다.
        PlayerPrefs.SetInt(key, upgrade.Level);

        // 디스크에 바로 기록한다.
        PlayerPrefs.Save();
    }

    // 계정과 업그레이드 종류마다 다른 PlayerPrefs 키를 만드는 유일한 곳. 예: capy@clicker.dev_Upgrade_ClickFlat
    private string GetKey(UpgradeType type)
    {
        return $"{_email}_{KeyPrefix}{type}";
    }
}
