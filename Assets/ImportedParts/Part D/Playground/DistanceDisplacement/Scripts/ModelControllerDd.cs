using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ModelControllerDd : MonoBehaviour
{
    [Header("Scene References")]
    public PlayingEventDdChannelSO playingEventChannel;
    public FinishedEventChannelSO finishedEventChannel;
    public ErrorEventChannelSO errorEventChannel;
    private ModelInterfaceDd modelConnector;
    void Awake()
    {
        if (transform.parent)
        {
            modelConnector = transform.parent.gameObject.GetComponent<ModelInterfaceDd>();
            playingEventChannel = modelConnector.playingEventChannel;
            finishedEventChannel = modelConnector.finishedEventChannel;
            errorEventChannel = modelConnector.errorEventChannel;
        }
        else
        {
            Debug.Log("No connectors");
        }
    }
}

