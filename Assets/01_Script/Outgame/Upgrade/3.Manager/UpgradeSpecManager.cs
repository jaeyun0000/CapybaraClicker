using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 로그인 화면에서 서버의 업그레이드 기획 값 표를 받아 검사한 뒤, 씬이 바뀌어도 들고 있는 싱글톤 클래스.
// 받지 못하거나 표가 틀리면 Specs를 비워 두고, UpgradeManager가 SO의 표를 쓴다.
public class UpgradeSpecManager : SingletonBehaviour<UpgradeSpecManager>
{
    private const string SpecTablePath = "/tables/upgrade_spec";
    private const string FallbackWarning = "SO의 업그레이드 기획 값을 대신 씁니다.";

    // 서버에서 받아 검사를 마친 기획 값 표. 받기 전이나 받지 못했으면 null이다.
    public IReadOnlyList<UpgradeSpec> Specs { get; private set; }

    protected override void OnAwake()
    {
        // 로그인 화면에서 받은 표를 게임 화면까지 들고 간다.
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 서버에 업그레이드 기획 값 표를 요청하고 답이 올 때까지 기다린다.
        ServerResponse response = await ServerApi.GetAsync(SpecTablePath);

        // 요청이 실패했으면 경고를 남기고 SO의 표를 쓰게 둔다.
        if (!response.IsSuccess)
        {
            Specs = null;
            Debug.LogWarning($"{name}: 서버에서 업그레이드 기획 값을 받지 못했습니다(상태 코드: {response.StatusCode}). {FallbackWarning}");
            return;
        }

        try
        {
            // 받은 JSON을 기획 값으로 바꾸고, SO와 같은 규칙으로 검사한 뒤에야 쓴다.
            List<UpgradeSpec> specs = UpgradeSpecTableDTO.ToSpecs(response.Body);
            UpgradeSpec.ValidateTable(specs, "서버 업그레이드 기획 값");
            Specs = specs;
        }
        catch (InvalidOperationException exception)
        {
            // 표가 틀렸으면 이유를 남기고 SO의 표를 쓰게 둔다.
            Specs = null;
            Debug.LogWarning($"{name}: {exception.Message} {FallbackWarning}");
        }
    }
}
