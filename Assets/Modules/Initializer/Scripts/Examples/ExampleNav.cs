using UnityEngine;

public class ExampleNav : MonoBehaviour
{
    private NavigateToChannelSO navigateToChannelSO;
    void OnEnable()
    {
        navigateToChannelSO = GetComponentInParent<InitConnector>().NavigateToChannel;
    }

    public void ClickSample()
    {
        navigateToChannelSO.RaiseEvent("sample");
    }
}
