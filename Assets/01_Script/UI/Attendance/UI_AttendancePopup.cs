using System;
using UnityEngine;
using UnityEngine.UI;

// 출석 창을 열고 닫으며, 켜질 때 연출을 끄고 7칸에 보상을 그리는 UI 클래스.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject[] _effects;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    public void Open()
    {
        throw new NotImplementedException();
    }

    public void Close()
    {
        throw new NotImplementedException();
    }
}
