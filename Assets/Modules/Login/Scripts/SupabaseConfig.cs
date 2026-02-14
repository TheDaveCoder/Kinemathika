using UnityEngine;
using Newtonsoft.Json;

public static class SupabaseConfig
{
    private class ConfigData
    {
        public string baseUrl;
        public string apiKey;
    }

    private static bool _initialized = false;
    private static string _baseUrl = "";
    private static string _apiKey = "";

    private static void EnsureLoaded()
    {
        if (_initialized) return;
        _initialized = true;

        try
        {
            var textAsset = Resources.Load<TextAsset>("supabase_config");
            if (textAsset != null)
            {
                var cfg = JsonConvert.DeserializeObject<ConfigData>(textAsset.text);
                if (cfg != null)
                {
                    _baseUrl = cfg.baseUrl ?? "";
                    _apiKey = cfg.apiKey ?? "";
                }
            }
        }
        catch { }
    }

    public static string BaseUrl
    {
        get { EnsureLoaded(); return _baseUrl; }
    }

    public static string ApiKey
    {
        get { EnsureLoaded(); return _apiKey; }
    }
}
