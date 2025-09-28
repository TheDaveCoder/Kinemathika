using Esper.ESave;
using TMPro;
using UnityEngine;

public class SampleHome : MonoBehaviour
{
    [SerializeField] private TMP_Text textField;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable()
    {
        GetComponentInParent<InitConnector>().LoadingEndChannel.RaiseEvent();
        GetComponentInParent<InitConnector>().RdUserIdChannel.RaiseEvent(new RequestData<string>("userId", userId =>
        {
            textField.text = userId;
        }));
    }
}
