using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Test_SimController : MonoBehaviour
{
    [Header("Event Channels")]
    [SerializeField] private FinishedEventChannelSO finishedEventChannelIdeal;
    [SerializeField] private FinishedEventChannelSO finishedEventChannelUser;
    [SerializeField] private PlayingEventChannelSO playingEventChannelIdeal;
    [SerializeField] private PlayingEventChannelSO playingEventChannelUser;
    [Header("Local References")]
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private GameObject ModelConnector;
    [SerializeField] private InitializeCatalogsTest initializer;

    void Awake()
    {
        finishedEventChannelUser.OnEventRaised += HandleFinish;
    }

    void OnDestroy()
    {
        finishedEventChannelUser.OnEventRaised -= HandleFinish;
    }

    private void HandleFinish()
    {
        // do finished
    }

    public void DoWait()
    {
        Transform modelConnectorTransform = ModelConnector.transform;
        Destroy(modelConnectorTransform.GetChild(0).gameObject);
        Destroy(modelConnectorTransform.GetChild(1).gameObject);
        initializer.ModelSpawn();
    }

    public void BeginPlay()
    {
        if (float.TryParse(inputField.text, out float studentAnswer))
        {
            DoWait();
            StartCoroutine(DelayPlay(() =>
            {
                playingEventChannelIdeal.RaiseEvent(initializer.correctAnswer);
                playingEventChannelUser.RaiseEvent(studentAnswer);
            }));

        }
        else
        {
            Debug.Log("Invalid Characters in Input Field");
        }

    }

    private IEnumerator DelayPlay(Action action = null)
    {
        yield return new WaitForSeconds(0.25f);
        action?.Invoke();
    }
}
