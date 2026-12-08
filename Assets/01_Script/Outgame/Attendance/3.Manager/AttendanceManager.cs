using System;
using UnityEngine;

// 출석 보상 표를 들고 시작할 때 검사하며, 칸의 보상을 돌려주는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void OnAwake()
    {
        // 보상 표가 연결되지 않았으면 출석을 시작할 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("출석 보상 표가 연결되지 않았습니다.");
        }

        // 보상 표가 규칙에 맞는지 검사한다. 틀리면 예외가 그대로 올라간다.
        _rewardTable.Validate();
    }

    public Currency GetReward(int day)
    {
        // 그 일차의 보상을 표에서 읽어 돌려준다.
        return _rewardTable.GetReward(day);
    }
}
