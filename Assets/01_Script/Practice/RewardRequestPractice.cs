using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// 서버에서 출석 보상표를 JSON으로 받아 C# 객체로 읽는 연습 스크립트
public class RewardRequestPractice : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

    private void Start()
    {
        StartCoroutine(GetRewards());
    }

    private IEnumerator GetRewards()
    {
        // 주소로 GET 요청을 만든다
        using UnityWebRequest request = UnityWebRequest.Get(_url);

        // 요청을 보내고 응답이 올 때까지 기다린다
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"보상표를 받지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
            yield break;
        }

        // 받은 JSON을 C# 객체로 바꾼다. 서버가 목록을 rewards라는 이름으로 감싸 보낸다
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);

        // 칸의 순서가 아니라 이름으로 값을 꺼낸다
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
        }
    }
}
