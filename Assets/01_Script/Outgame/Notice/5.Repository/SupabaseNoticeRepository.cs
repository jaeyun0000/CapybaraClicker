using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// Supabase의 notices 표를 바로 읽어 공지 목록으로 바꾸는 저장소.
public class SupabaseNoticeRepository : INoticeRepository
{
    public async UniTask<IReadOnlyList<Notice>> LoadAllAsync()
    {
        // notices 표의 모든 행을 받는다. 받지 못하면 경고를 남기고 null을 돌려준다.
        List<NoticeDTO> rows;
        try
        {
            rows = await SupabaseApi.GetAllAsync<NoticeDTO>();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            Debug.LogWarning($"공지를 받지 못했습니다: {exception.Message}");
            return null;
        }

        // 행을 하나씩 공지로 바꾼다.
        List<Notice> notices = new List<Notice>();
        foreach (NoticeDTO row in rows)
        {
            // 종류 글자를 읽지 못하면 일반 공지로 본다.
            if (!Enum.TryParse(row.Type, out NoticeType type) || !Enum.IsDefined(typeof(NoticeType), type))
            {
                Debug.LogWarning($"{row.Id}번 공지의 종류 '{row.Type}'를 알 수 없어 공지로 보여 줍니다.");
                type = NoticeType.Notice;
            }

            // 제목이 비어 잘못된 행은 빼고 나머지를 보여 준다.
            try
            {
                notices.Add(new Notice(row.Id, type, row.Title, row.Description));
            }
            catch (ArgumentException exception)
            {
                Debug.LogWarning(exception.Message);
            }
        }

        // 번호 순으로 늘어놓는다.
        notices.Sort((a, b) => a.Id.CompareTo(b.Id));
        return notices;
    }
}