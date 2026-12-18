using System;
using System.Net.Http;
using System.Text.Json;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Exceptions;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Responses;

// 게임 서버를 거치지 않고 Supabase의 player_data 표에 진행 데이터를 바로 읽고 쓰는 저장소.
// SupabaseAuthService로 로그인한 세션으로 요청하므로, 표의 RLS 규칙이 그 계정의 줄만 읽고 쓰게 한다.
public class SupabasePlayerDataRepository : PlayerDataRepositoryBase
{
    protected override async UniTask<ServerResponse> ReadAsync()
    {
        Client client = await SupabaseApi.GetClientAsync();

        // 로그인하지 않았으면 읽을 줄이 없다.
        string userId = client.Auth.CurrentUser?.Id;
        if (string.IsNullOrEmpty(userId))
        {
            return new ServerResponse(401, null);
        }

        // 내 user_id의 줄을 읽는다. 저장한 적이 없으면 줄이 없으므로 빈 데이터 {}를 돌려준다.
        try
        {
            ModeledResponse<PlayerDataRow> response = await client.From<PlayerDataRow>().Where(row => row.UserId == userId).Get();
            PlayerDataRow saved = response.Model;
            return new ServerResponse(200, saved == null ? "{}" : saved.Data.GetRawText());
        }
        catch (PostgrestException exception)
        {
            return new ServerResponse(exception.StatusCode, exception.Content);
        }
        catch (HttpRequestException exception)
        {
            // Supabase에 닿지 못했다.
            return new ServerResponse(0, exception.Message);
        }
    }

    protected override async UniTask<ServerResponse> WriteAsync(string json)
    {
        Client client = await SupabaseApi.GetClientAsync();

        // 로그인하지 않았으면 쓸 줄이 없다.
        string userId = client.Auth.CurrentUser?.Id;
        if (string.IsNullOrEmpty(userId))
        {
            return new ServerResponse(401, null);
        }

        // 내 user_id 줄에 진행 데이터 전체를 넣는다. 줄이 없으면 새로 만들고, 있으면 바꾼다.
        PlayerDataRow row = new PlayerDataRow
        {
            UserId = userId,
            Data = JsonDocument.Parse(json).RootElement.Clone(),
            UpdatedAt = DateTime.UtcNow,
        };

        try
        {
            await client.From<PlayerDataRow>().Upsert(row);
            return new ServerResponse(200, null);
        }
        catch (PostgrestException exception)
        {
            return new ServerResponse(exception.StatusCode, exception.Content);
        }
        catch (HttpRequestException exception)
        {
            return new ServerResponse(0, exception.Message);
        }
    }
}

// player_data 표의 한 줄. 열 이름은 표와 같아야 한다.
[Table("player_data")]
public class PlayerDataRow : BaseModel
{
    // 줄 주인의 계정 ID. 이 값으로 줄을 찾고, 저장할 때도 넣는다.
    [PrimaryKey("user_id", true)]
    public string UserId { get; set; }

    // 진행 데이터 JSON(재화와 업그레이드).
    [Column("data")]
    public JsonElement Data { get; set; }

    // 마지막으로 저장한 시각(UTC).
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
