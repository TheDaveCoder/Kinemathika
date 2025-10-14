using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Pg_Ac_ModelController : MonoBehaviour
{
    [Header("Scene References")]
    public PlayingEventChannelSO_Playground playingEventChannel;
    public FinishedEventChannelSO_Playground finishedEventChannel;
    private Pg_Ac_ModelConnector _pgAcModelConnector;
    void Awake()
    {
        if (transform.parent)
        {
            _pgAcModelConnector = transform.parent.gameObject.GetComponent<Pg_Ac_ModelConnector>();
            playingEventChannel = _pgAcModelConnector.playingEventChannel;
            finishedEventChannel = _pgAcModelConnector.finishedEventChannel;
        }
        else
        {
            Debug.Log("No connectors");
        }
    }
}