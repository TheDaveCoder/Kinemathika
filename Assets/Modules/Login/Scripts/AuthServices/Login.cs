using TMPro;
using UnityEngine;

public class LoginServices : MonoBehaviour
{
    [Header("Init Connector")]
    [SerializeField] private InitConnector _initConnector;
    [Header("Login References")]
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    // Event Channels
    private ModalOpenChannelSO _modalOpenChannel;
    private ModalCloseChannelSO _modalCloseChannel;
    private SwitchToChannelSO _switchToChannel;
    private SupabaseAuth _auth;

    void Start()
    {
        _auth = new SupabaseAuth();
        if (PlayerPrefs.HasKey("sb_access_token"))
        {
            Debug.Log("Access token: " + PlayerPrefs.GetString("sb_access_token"));
        }
    }

    void OnEnable()
    {
        _modalOpenChannel = _initConnector.ModalOpenChannel;
        _modalCloseChannel = _initConnector.ModalCloseChannel;
        _switchToChannel = _initConnector.SwitchToChannel;
    }

    public async void OnLoginButtonClicked()
    {
        try
        {
            Debug.Log("Login Module: Logging in...");
            _modalOpenChannel.RaiseEvent(new ModalPayload("modal_busy", "Busy", "logging in..."));
            bool online = await InternetConnectionTester.HasInternetAsync();

            if (!online)
            {
                Debug.Log("No internet connection.");
                _modalCloseChannel.RaiseEvent("modal_busy");
                _modalOpenChannel.RaiseEvent(new ModalPayload("modal_def", "Login Failed", "No internet connection."));
                return;
            }
            var loginResponse = await _auth.SignInAsync(_emailInput.text.Trim(), _passwordInput.text);
            _modalCloseChannel.RaiseEvent("modal_busy");
            if (!loginResponse.Success)
            {
                Debug.Log("Login failed: " + loginResponse.Message);
                _modalOpenChannel.RaiseEvent(new ModalPayload("modal_def", "Login Failed", loginResponse.Message));
            }
            else
            {
                Debug.Log(loginResponse.Message);
                // Otherwise, Login is successful - save user info in PlayerPrefs
                Debug.Log("Welcome " + loginResponse.Data.user.email);
                Debug.Log("Access Token: " + loginResponse.Data.access_token);
                PlayerPrefs.SetString("sb_access_token", loginResponse.Data.access_token);
                PlayerPrefs.SetString("sb_refresh_token", loginResponse.Data.refresh_token);
                PlayerPrefs.SetString("sb_name", loginResponse.Data.user.user_metadata["name"]);
                PlayerPrefs.SetString("sb_role", loginResponse.Data.user.user_metadata["role"]);
                PlayerPrefs.SetString("sb_user_id", loginResponse.Data.user.id);
                PlayerPrefs.SetString("sb_school_id", loginResponse.Data.user.user_metadata["school_id"]);
                if (PlayerPrefs.GetString("sb_role").Equals("teacher"))
                {
                    PlayerPrefs.SetString("sb_class_id", "N/A");
                }
                else
                {
                    PlayerPrefs.SetString("sb_class_id", loginResponse.Data.user.user_metadata["class_id"]);
                }
                PlayerPrefs.Save();

                // Raise module switcher event to switch to the next module
                _switchToChannel.RaiseEvent(new SwitchPayload("launcher", "login"));
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log(ex);
        }
    }
}
