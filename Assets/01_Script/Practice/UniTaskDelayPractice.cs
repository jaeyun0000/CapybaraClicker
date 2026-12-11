using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 코루틴과 UniTask로 같은 시간을 기다려 보는 연습 스크립트
public class UniTaskDelayPractice : MonoBehaviour
{
    private async void Start()
    {
        Debug.Log($"시작: {Time.time:F1}초");

        // 코루틴으로 3초 기다리기
        StartCoroutine(WaitWithCoroutine());

        // UniTask로 3초 기다리기. 3000은 밀리초(1000분의 1초)다
        await UniTask.Delay(3000);
        Debug.Log($"UniTask가 기다렸습니다: {Time.time:F1}초");
    }

    private IEnumerator WaitWithCoroutine()
    {
        yield return new WaitForSeconds(3f);
        Debug.Log($"코루틴이 기다렸습니다: {Time.time:F1}초");
    }
}
