using System;
using UnityEngine;

// 출석 보상 표를 들고 시작할 때 검사하며, 칸의 보상을 돌려주는 싱글톤 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    public Currency GetReward(int day)
    {
        throw new NotImplementedException();
    }
}
