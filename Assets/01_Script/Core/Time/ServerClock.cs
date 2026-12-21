using System;
using System.Globalization;
using Cysharp.Threading.Tasks;
using UnityEngine;

public static class ServerClock
{
    // 서버로부터 읽어온 시간
    private static DateTime _serverTime;

    private static double _receivedAt;

    public static bool IsSynced { get; private set; }

    public static DateTime Now => _serverTime.AddSeconds(Time.realtimeSinceStartupAsDouble - _receivedAt);

    public static DateTime Today => Now.Date;

    public static async UniTask<bool> SyncAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/time");

        if (!response.IsSuccess)
        {
            Debug.LogWarning($"서버 시각을 받지 못했습니다: {response.StatusCode}");
            return false;
        }

        ServerTime serverTime = JsonUtility.FromJson<ServerTime>(response.Body);
        _serverTime = DateTimeOffset.Parse(serverTime.now, CultureInfo.InvariantCulture).DateTime;

        _receivedAt = Time.realtimeSinceStartupAsDouble;
        IsSynced = true;
        return true;
    }
}