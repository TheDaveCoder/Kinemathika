using System;
using System.Collections.Generic;

public class LoginRequest
{
    public string email { get; set; } = "";
    public string password { get; set; } = "";
}

public class LoginResponse
{
    public string access_token { get; set; } = "";
    public string token_type { get; set; } = "";
    public int expires_in { get; set; }
    public long expires_at { get; set; }
    public string refresh_token { get; set; } = "";
    public SupabaseUser user { get; set; } = new();
}

public class SupabaseUser
{
    public string id { get; set; } = "";
    public string aud { get; set; } = "";
    public string role { get; set; } = "";
    public string email { get; set; } = "";
    public DateTime? email_confirmed_at { get; set; }
    public string phone { get; set; } = "";
    public DateTime? confirmed_at { get; set; }
    public DateTime? last_sign_in_at { get; set; }
    public Dictionary<string, object> app_metadata { get; set; } = new();
    public Dictionary<string, string> user_metadata { get; set; } = new();
    public List<SupabaseIdentity> identities { get; set; } = new();
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public bool is_anonymous { get; set; }
}

public class SupabaseIdentity
{
    public string identity_id { get; set; } = "";
    public string id { get; set; } = "";
    public string user_id { get; set; } = "";
    public Dictionary<string, object> identity_data { get; set; } = new();
    public string provider { get; set; } = "";
    public DateTime? last_sign_in_at { get; set; }
    public DateTime created_at { get; set; }
    public DateTime updated_at { get; set; }
    public string email { get; set; } = "";
}
