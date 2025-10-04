using UnityEngine;
using Esper.ESave;

public class Logout : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    public void DoLogout()
    {
        // Clear Session
        PlayerPrefs.DeleteKey("sb_access_token");
        PlayerPrefs.DeleteKey("sb_refresh_token");
        PlayerPrefs.DeleteKey("sb_name");
        PlayerPrefs.DeleteKey("sb_role");
        PlayerPrefs.DeleteKey("sb_user_id");
        PlayerPrefs.DeleteKey("sb_school_id");
        PlayerPrefs.DeleteKey("sb_class_id");
        PlayerPrefs.DeleteKey("sb_teacher_in_charge_id");
        PlayerPrefs.DeleteKey("playmode-available");
        PlayerPrefs.DeleteKey("is-setup");
        PlayerPrefs.Save();
        // Navigate
        _initConnector.ResetAppChannel.RaiseEvent();
    }
}
