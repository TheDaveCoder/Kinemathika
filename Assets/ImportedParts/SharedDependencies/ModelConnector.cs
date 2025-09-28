using UnityEngine;

public class ModelConnector : MonoBehaviour
{
    [Header("Local Channels")]
    public PlayingEventChannelSO playingEventChannel;
    public FinishedEventChannelSO finishedEventChannel;
    public ErrorEventChannelSO errorEventChannel;

    void OnDestroy()
    {
        playingEventChannel.OnEventRaised = null;
        finishedEventChannel.OnEventRaised = null;
        errorEventChannel.OnEventRaised = null;
    }
}
