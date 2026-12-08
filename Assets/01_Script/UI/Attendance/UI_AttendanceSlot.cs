using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나에 일차, 보상 글, 재화 아이콘을 그리는 UI 클래스.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;

    public void SetReward(int day, Currency reward, Sprite icon)
    {
        throw new NotImplementedException();
    }
}
