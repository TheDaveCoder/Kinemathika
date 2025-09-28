using UnityEngine;

public class SampleEnder : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponentInParent<InitConnector>().LoadingEndChannel.RaiseEvent();
    }
}
