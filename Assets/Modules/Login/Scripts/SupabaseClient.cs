using UnityEngine.Networking;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class SupabaseAuth
{
    private readonly string _baseUrl;
    private readonly string _apiKey;

    public SupabaseAuth()
    {
        _baseUrl = SupabaseConfig.BaseUrl;
        _apiKey = SupabaseConfig.ApiKey;
    }

    public async Task<AuthResult> SignInAsync(string email, string password)
    {
        Debug.Log($"Base url: {_baseUrl}");
        Debug.Log($"Base url: {_apiKey}");
        string url = $"{_baseUrl}/auth/v1/token?grant_type=password";
        var signInData = new LoginRequest { email = email, password = password };
        string json = JsonConvert.SerializeObject(signInData);

        using (UnityWebRequest req = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();

            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Content-Type", "application/json");

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.ConnectionError ||
                req.result == UnityWebRequest.Result.ProtocolError)
            {
                string message = "Something went wrong. Please try again.";

                if (req.result == UnityWebRequest.Result.ConnectionError)
                    message = "No internet connection. Please check your network.";

                else if (!string.IsNullOrEmpty(req.downloadHandler.text))
                {
                    try
                    {
                        var error = JsonConvert.DeserializeObject<SupabaseError>(req.downloadHandler.text);
                        if (error.error_code == "invalid_credentials")
                            message = "Invalid email or password.";
                        else
                            message = error.msg ?? message;
                    }
                    catch { }
                }

                return AuthResult.Fail(message);
            }

            var data = JsonConvert.DeserializeObject<LoginResponse>(req.downloadHandler.text);
            return AuthResult.Ok(data);
        }
    }

    public async Task<AuthResult> SendPasswordResetEmailAsync(string email)
    {
        string url = $"{_baseUrl}/auth/v1/recover";
        var payload = new { email };
        string json = JsonConvert.SerializeObject(payload);

        using (var req = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Content-Type", "application/json");

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.ConnectionError ||
                req.result == UnityWebRequest.Result.ProtocolError)
            {
                string message = req.result == UnityWebRequest.Result.ConnectionError
                    ? "No internet connection. Please check your network."
                    : "Failed to send reset email.";

                if (!string.IsNullOrEmpty(req.downloadHandler.text))
                {
                    try
                    {
                        var error = JsonConvert.DeserializeObject<SupabaseError>(req.downloadHandler.text);
                        message = error.msg ?? message;
                    }
                    catch { }
                }

                return AuthResult.Fail(message);
            }

            return AuthResult.Ok(null);
        }
    }

    // Validates the current access token by hitting the /user endpoint.
    public async Task<bool> ValidateTokenAsync(string accessToken)
    {
        string url = $"{_baseUrl}/auth/v1/user";

        using (var req = UnityWebRequest.Get(url))
        {
            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Authorization", $"Bearer {accessToken}");

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            return req.result == UnityWebRequest.Result.Success;
        }
    }

    // Refreshes the token using the refresh token.
    public async Task<AuthResult> RefreshTokenAsync(string refreshToken)
    {
        string url = $"{_baseUrl}/auth/v1/token?grant_type=refresh_token";
        var payload = new { refresh_token = refreshToken };
        string json = JsonConvert.SerializeObject(payload);

        using (var req = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();

            req.SetRequestHeader("apikey", _apiKey);
            req.SetRequestHeader("Content-Type", "application/json");

            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

            if (req.result == UnityWebRequest.Result.ConnectionError ||
                req.result == UnityWebRequest.Result.ProtocolError)
            {
                string message = "Token refresh failed.";

                if (!string.IsNullOrEmpty(req.downloadHandler.text))
                {
                    try
                    {
                        var error = JsonConvert.DeserializeObject<SupabaseError>(req.downloadHandler.text);
                        message = error.msg ?? message;
                    }
                    catch { }
                }

                return AuthResult.Fail(message);
            }

            var data = JsonConvert.DeserializeObject<LoginResponse>(req.downloadHandler.text);
            return AuthResult.Ok(data);
        }
    }

    public void UpdateCachedSession(AuthResult authResult)
    {
        PlayerPrefs.SetString("sb_access_token", authResult.Data.access_token);
        PlayerPrefs.SetString("sb_refresh_token", authResult.Data.refresh_token);
        PlayerPrefs.SetString("sb_name", authResult.Data.user.user_metadata["name"]);
        PlayerPrefs.SetString("sb_role", authResult.Data.user.user_metadata["role"]);
        PlayerPrefs.SetString("sb_user_id", authResult.Data.user.id);
        PlayerPrefs.SetString("sb_school_id", authResult.Data.user.user_metadata["school_id"]);
        if (PlayerPrefs.GetString("sb_role").Equals("teacher"))
        {
            PlayerPrefs.SetString("sb_class_id", "N/A");
        }
        else
        {
            PlayerPrefs.SetString("sb_class_id", authResult.Data.user.user_metadata["class_id"]);
        }
        PlayerPrefs.Save();
    }
}

public class SupabaseError
{
    public int code { get; set; }
    public string error_code { get; set; }
    public string msg { get; set; }
}
