using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// ORM 기법
[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
}