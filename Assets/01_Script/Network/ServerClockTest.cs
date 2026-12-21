using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 기기 시각과 서버 시각을 Console에 나란히 찍어 보는 연습 스크립트
public class ServerClockTest : MonoBehaviour
{
    private async void Start()
    {
        // 서버 시각을 받는다. 받지 못했으면 끝낸다
        bool isSynced = await ServerClock.SyncAsync();
        if (!isSynced)
        {
            return;
        }

        // 기기의 시계와 서버의 시계를 나란히 찍는다
        Debug.Log($"기기: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Debug.Log($"서버: {ServerClock.Now:yyyy-MM-dd HH:mm:ss}");

        // 실제 시간으로 3초 뒤에 다시 찍어, 받은 뒤로 흐른 시간이 더해지는지 본다
        await UniTask.Delay(TimeSpan.FromSeconds(3), DelayType.Realtime);
        Debug.Log($"서버(3초 뒤): {ServerClock.Now:yyyy-MM-dd HH:mm:ss}");
    }
}