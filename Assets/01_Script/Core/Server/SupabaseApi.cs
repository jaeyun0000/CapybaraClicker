using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;

public static class SupabaseApi
{
    // Supabase 프로젝트의 주소와 공개 키
    private const string Url = "https://gscbloxsnuovbbyvdobo.supabase.co";
    private const string PublishableKey = "sb_publishable_1jrdoH_-hzEmcmzu3YLsHg_82U7jts2";

    private static Client _client;

    public static async UniTask<Client> GetClientAsync()
    {
        if (_client != null)
        {
            return _client;
        }

        SupabaseOptions options = new SupabaseOptions
        {
            AutoConnectRealtime = false,
            AutoRefreshToken = false,
        };

        Client client = new Client(Url, PublishableKey, options);
        await client.InitializeAsync();
        _client = client;
        return _client;
    }

    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        Client client = await GetClientAsync();

        var response = await client.From<T>().Get();
        return response.Models;
    }
}