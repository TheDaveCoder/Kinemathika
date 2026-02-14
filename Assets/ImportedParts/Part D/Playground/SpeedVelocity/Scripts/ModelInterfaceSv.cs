using UnityEngine;

public class ModelInterfaceSv : MonoBehaviour
{
    [Header("Local Channels")]
    public PlayingEventSvChannelSO playingEventChannel;
    public FinishedEventChannelSO finishedEventChannel;
    public ErrorEventChannelSO errorEventChannel;
}
