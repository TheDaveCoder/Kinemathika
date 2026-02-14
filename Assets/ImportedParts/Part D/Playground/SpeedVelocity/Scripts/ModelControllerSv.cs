using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ModelControllerSv : MonoBehaviour
{
    [Header("Scene References")]
    public PlayingEventSvChannelSO playingEventChannel;
    public FinishedEventChannelSO finishedEventChannel;
    public ErrorEventChannelSO errorEventChannel;
    private ModelInterfaceSv modelConnector;
    void Awake()
    {
        if (transform.parent)
        {
            modelConnector = transform.parent.gameObject.GetComponent<ModelInterfaceSv>();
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

