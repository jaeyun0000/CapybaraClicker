using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// ServerApi의 두 GetAsync로 덧셈 결과와 출석 보상표를 받아 보는 연습 스크립트
public class ServerApiPractice : MonoBehaviour
{
    private async void Start()
    {
        // 1. 두 수를 쿼리 매개변수로 보낸다
        Dictionary<string, string> parameters = new Dictionary<string, string>
        {
            { "number1", "1" },
            { "number2", "2" }
        };

        ServerResponse sum = await ServerApi.GetAsync("/add", parameters);
        if (sum.IsSuccess)
        {
            Debug.Log($"덧셈 결과: {sum.Body}");
        }

        // 2. 출석 보상표는 경로만 보낸다
        AttendanceRewardTableDTO table = await LoadRewardTableAsync();

        // 받지 못했으면 여기서 끝낸다
        if (table == null)
        {
            return;
        }

        // 돌려받은 표로 7일 동안 받는 젬을 더한다
        int gem = 0;
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            if (reward.type == "Gem")
            {
                gem += reward.amount;
            }
        }

        Debug.Log($"보상표를 받았습니다. 7일 동안 받는 젬: {gem}");
    }

    // 서버에서 출석 보상표를 받아 C# 객체로 돌려준다. 받지 못하면 null을 돌려준다
    private async UniTask<AttendanceRewardTableDTO> LoadRewardTableAsync()
    {
        // GET 요청을 보내고 답이 올 때까지 기다린다
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");

        // 실패했으면 상태 코드를 남기고 null을 돌려준다
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"보상표를 받지 못했습니다: {response.StatusCode}");
            return null;
        }

        // 받은 JSON을 C# 객체로 바꾼다. 서버가 목록을 rewards라는 이름으로 감싸 보낸다
        return JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
    }
}
