using TMPro;
using UnityEngine;

public class ForgotPasswordService : MonoBehaviour
{
    [Header("Forget Password References")]
    [SerializeField] private TMP_InputField _emailInputForget;
    private SupabaseAuth _auth;

    void Start()
    {
        _auth = new SupabaseAuth();
    }

    public async void OnPasswordForgetButtonClicked()
    {
        try
        {
            Debug.Log("Login Module: Sending Forget Password Email...");
            var fpResponse = await _auth.SendPasswordResetEmailAsync(_emailInputForget.text.Trim());
            if (!fpResponse.Success)
            {
                Debug.Log("Email not sent: " + fpResponse.Message);
                // Modal System to show error
            }
            else
            {
                Debug.Log(fpResponse.Message);
                // Otherwise, Request was successful - show modal that email has been sent
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log(ex);
        }
    }
}
