using UnityEngine;

public class ModelInterfaceDd : MonoBehaviour
{
    [Header("Local Channels")]
    public PlayingEventDdChannelSO playingEventChannel;
    public FinishedEventChannelSO finishedEventChannel;
    public ErrorEventChannelSO errorEventChannel;
}
