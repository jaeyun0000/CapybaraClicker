using System.Collections.Generic;
using UnityEngine;

// Supabase에서 공지를 바로 받아 Console에 찍어 보는 연습 스크립트
public class SupabaseTest : MonoBehaviour
{
    private async void Start()
    {
        // notices 테이블의 모든 행을 받는다
        List<NoticeDTO> notices = await SupabaseApi.GetAllAsync<NoticeDTO>();
        Debug.Log($"공지 {notices.Count}개를 받았습니다.");

        // 한 줄씩 찍는다
        foreach (NoticeDTO notice in notices)
        {
            Debug.Log($"{notice.Id}번 공지: {notice.Title}");
        }
    }
}