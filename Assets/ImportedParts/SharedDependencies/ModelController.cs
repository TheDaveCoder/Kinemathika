using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ModelController : MonoBehaviour
{
    [Header("Scene References")]
    public PlayingEventChannelSO playingEventChannel;
    public FinishedEventChannelSO finishedEventChannel;
    public ErrorEventChannelSO errorEventChannel;
    private ModelConnector modelConnector;
    void Awake()
    {
        if (transform.parent)
        {
            modelConnector = transform.parent.gameObject.GetComponent<ModelConnector>();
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

