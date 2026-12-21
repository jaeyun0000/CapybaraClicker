using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// notices 테이블의 한 행. 괄호 안에 열 이름을 적는다
[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("description")] public string Description { get; set; }
}