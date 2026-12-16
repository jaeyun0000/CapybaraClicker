using System;
using Gpm.Ui;
using UnityEngine;

// 업그레이드 종류마다 데이터를 하나씩 InfiniteScroll에 넣어, 화면에 보이는 칸만 만들어 재활용하게 하는 UI 클래스.
public class UI_UpgradeList : MonoBehaviour
{
    [SerializeField] private InfiniteScroll _scroll;

    private void Start()
    {
        // 업그레이드 종류를 순서대로 돌며 한 칸씩 데이터를 넣는다. 칸 오브젝트는 InfiniteScroll이 보이는 만큼만 만든다.
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            _scroll.InsertData(new UpgradeItemData(type));
        }
    }
}
