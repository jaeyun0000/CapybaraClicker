using System;

// 공지 하나. 번호로 구분하고, 만든 뒤에는 바뀌지 않는다.
public class Notice
{
    public long Id { get; }
    public NoticeType Type { get; }
    public string Title { get; }
    public string Description { get; }

    public Notice(long id, NoticeType type, string title, string description)
    {
        // 제목이 없는 공지는 만들지 않는다.
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException($"{id}번 공지의 제목이 비어 있습니다.", nameof(title));
        }

        // 값을 넣는다. 내용이 없으면 빈 글자로 둔다.
        Id = id;
        Type = type;
        Title = title;
        Description = description ?? string.Empty;
    }
}