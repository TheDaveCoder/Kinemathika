using UnityEngine;
using System.Threading.Tasks;
using System;

public class Launcher : MonoBehaviour
{
    [SerializeField] private GameObject splashScreen;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }

    async void OnEnable()
    {
        if (PlayerPrefs.HasKey("sb_access_token"))
        {
            // Test connection
            bool online = await InternetConnectionTester.HasInternetAsync();

            if (!online)
            {
                Debug.Log("No internet connection, using cached credentials and continuing to home screen.");
                Navigate("launcher");
                return;
            }

            // Continue with auth

            var supabaseClient = new SupabaseAuth();
            string token = PlayerPrefs.GetString("sb_access_token");
            Debug.Log("sb_access_token: " + token);
            try
            {
                bool isValid = await supabaseClient.ValidateTokenAsync(token);

                if (isValid)
                {
                    Debug.Log("Token is valid. Proceed to the main application.");
                    Navigate("launcher");
                    return;
                }
                else
                {
                    Debug.Log("Token is invalid or expired. Trying to refresh.");
                    AuthResult authResult = await supabaseClient.RefreshTokenAsync(PlayerPrefs.GetString("sb_refresh_token"));
                    if (authResult.Success)
                    {
                        Debug.Log("Refresh success");
                        supabaseClient.UpdateCachedSession(authResult);
                        Navigate("launcher");
                        return;
                    }
                    else
                    {
                        Debug.Log("Refresh Token expired. Redirecting to login.");
                        Debug.Log("Message: " + authResult.Message);
                        ClearSession();
                        Navigate("login");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Log($"Launcher: request failed: {ex}");
                Debug.Log("Launcher: using cached user data");
                Navigate("launcher");
            }
        }
        else
        {
            Debug.Log("No user session found. Redirecting to login.");
            Navigate("login");
            return;
        }
    }

    private void Navigate(string module)
    {
        GetComponentInParent<InitConnector>().NavigateToChannel.RaiseEvent(module);
        CleanUp();
    }

    private void ClearSession()
    {
        PlayerPrefs.DeleteKey("sb_access_token");
        PlayerPrefs.DeleteKey("sb_refresh_token");
        PlayerPrefs.DeleteKey("sb_name");
        PlayerPrefs.DeleteKey("sb_role");
        PlayerPrefs.DeleteKey("sb_user_id");
        PlayerPrefs.DeleteKey("sb_school_id");
        PlayerPrefs.DeleteKey("sb_class_id");
        PlayerPrefs.Save();
    }

    private void CleanUp()
    {
        Destroy(splashScreen);
        Destroy(this.gameObject);
    }
}
