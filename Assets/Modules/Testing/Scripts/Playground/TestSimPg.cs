using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class TestSimPg : MonoBehaviour
{
    [Header("Event Channels")]
    [SerializeField] private PlayingEventChannelSO_Playground playingEventChannel;
    [SerializeField] private FinishedEventChannelSO_Playground finishedEventChannel;
    [Header("Local References")]
    [SerializeField] private TMP_InputField _initialVelocity;
    [SerializeField] private TMP_InputField _acceleration;
    [SerializeField] private TMP_InputField _duration;
    [SerializeField] private GameObject ModelConnector;
    [SerializeField] private PlaygroundTesting initializer;

    void Awake()
    {
        finishedEventChannel.OnEventRaised += HandleFinish;
    }

    void OnDestroy()
    {
        finishedEventChannel.OnEventRaised -= HandleFinish;
    }

    private void HandleFinish()
    {
        Debug.Log("Simulation Controller: Finished!");
    }

    public void DoWait()
    {
        Transform modelConnectorTransform = ModelConnector.transform;
        Destroy(modelConnectorTransform.GetChild(0).gameObject);
        initializer.ModelSpawn();
    }

    public void BeginPlay()
    {
        if (!float.TryParse(_initialVelocity.text, out float inputVelocity))
        {
            Debug.Log("Simulation Controller: Invalid input for initial velocity");
            return;
        }
        if (!float.TryParse(_acceleration.text, out float inputAcceleration))
        {
            Debug.Log("Simulation Controller: Invalid input for acceleration");
            return;
        }
        if (!float.TryParse(_duration.text, out float inputDuration))
        {
            Debug.Log("Simulation Controller: Invalid input for duration");
            return;
        }
        PlaygroundInputData pgInputPayload = new PlaygroundInputData
        {
            velocity = inputVelocity,
            acceleration = inputAcceleration,
            time = inputDuration
        };
        DoWait();
        StartCoroutine(DelayPlay(() =>
        {
            playingEventChannel.RaiseEvent(pgInputPayload);
        }));

    }

    private IEnumerator DelayPlay(Action action = null)
    {
        yield return new WaitForSeconds(0.25f);
        action?.Invoke();
    }
}
