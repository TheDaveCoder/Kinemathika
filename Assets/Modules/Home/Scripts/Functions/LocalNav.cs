using UnityEngine;

public class LocalNav : MonoBehaviour
{
    [SerializeField] string targetScreen = "menu";
    [SerializeField] LocalNavChannelSO _homeNavChannel;

    public void Navigate()
    {
        Debug.Log("Event Raised: Local Nav");
        _homeNavChannel.RaiseEvent(targetScreen);
    }
}
