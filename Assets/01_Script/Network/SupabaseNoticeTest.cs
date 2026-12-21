using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class SupabaseNoticeTest : MonoBehaviour
{
    private async Task Start()
    {
        List<NoticeDTO> notices = await SupabaseApi.GetAllAsync<NoticeDTO>();

        Debug.Log($"공지사항 개수: {notices.Count}");
        foreach (var notice in notices)
        {
            Debug.Log($"{notice.Id}: {notice.Title}");
        }
    }
}