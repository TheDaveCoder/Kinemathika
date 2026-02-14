using UnityEngine.Networking;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System;

// ----------------------------
// Error Models
// ----------------------------
public class SupabaseDbError
{
    public string code { get; set; }
    public string details { get; set; }
    public string hint { get; set; }
    public string message { get; set; }
}

public class SupabaseDbException : Exception
{
    public SupabaseDbError Error { get; }

    public SupabaseDbException(SupabaseDbError error) : base(error.message)
    {
        Error = error;
    }
}

// ----------------------------
// Database Client
// ----------------------------
public class SupabaseDb
{
    private readonly string _baseUrl;
    private readonly string _apiKey;

    public SupabaseDb()
    {
        _baseUrl = SupabaseConfig.BaseUrl;
        _apiKey = SupabaseConfig.ApiKey;
    }

    private SupabaseDbException BuildException(UnityWebRequest req)
    {
        SupabaseDbError err = null;
        try
        {
            if (!string.IsNullOrEmpty(req.downloadHandler.text))
                err = JsonConvert.DeserializeObject<SupabaseDbError>(req.downloadHandler.text);
        }
        catch { }

        if (err == null)
        {
            err = new SupabaseDbError
            {
                code = req.responseCode.ToString(),
                message = $"Request failed: {req.error}"
            };
        }

        return new SupabaseDbException(err);
    }

    // GET
    public async Task<T> SupabaseGetAsync<T>(string table, string accessToken, string schema = "public", string filter = "")
    {
        string url = $"{_baseUrl}/rest/v1/{table}{filter}";

        using (var req = UnityWebRequest.Get(url))
        {
            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Authorization", $"Bearer {accessToken}");
            req.SetRequestHeader("Accept-Profile", schema);

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success)
                return JsonConvert.DeserializeObject<T>(req.downloadHandler.text);

            throw BuildException(req);
        }
    }

    // POST
    public async Task<TResponse> SupabasePostAsync<TRequest, TResponse>(string table, TRequest payload, string accessToken, string schema = "public")
    {
        string url = $"{_baseUrl}/rest/v1/{table}";
        string json = JsonConvert.SerializeObject(payload);

        using (var req = new UnityWebRequest(url, "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            req.downloadHandler = new DownloadHandlerBuffer();

            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Authorization", $"Bearer {accessToken}");
            req.SetRequestHeader("Content-Type", "application/json");
            req.SetRequestHeader("Prefer", "return=representation");
            req.SetRequestHeader("Content-Profile", schema);

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.Success ||
                (req.result == UnityWebRequest.Result.ProtocolError && req.responseCode == 201))
            {
                return JsonConvert.DeserializeObject<TResponse>(req.downloadHandler.text);
            }

            throw BuildException(req);
        }
    }

    // PATCH
    public async Task SupabasePatchAsync<TRequest>(string table, TRequest payload, string filter, string accessToken, string schema = "public")
    {
        string url = $"{_baseUrl}/rest/v1/{table}{filter}";
        string json = JsonConvert.SerializeObject(payload);

        using (var req = new UnityWebRequest(url, "PATCH"))
        {
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
            req.downloadHandler = new DownloadHandlerBuffer();

            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Authorization", $"Bearer {accessToken}");
            req.SetRequestHeader("Content-Type", "application/json");
            req.SetRequestHeader("Content-Profile", schema);

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result != UnityWebRequest.Result.Success &&
                !(req.result == UnityWebRequest.Result.ProtocolError && req.responseCode == 204))
            {
                throw BuildException(req);
            }
        }
    }
}
