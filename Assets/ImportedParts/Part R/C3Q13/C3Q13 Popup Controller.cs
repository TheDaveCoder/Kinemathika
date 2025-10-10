using System.Collections.Generic;
using UnityEngine;

public class C3Q13PopupController : MonoBehaviour
{
    [SerializeField] private ModelController modelController;
    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private List<GameObject> popups = new List<GameObject>();
    [SerializeField] private int ErrorNumber = 0;
    void Start()
    {
        if (modelController != null)
        {
            errorEventChannel = modelController.errorEventChannel;
            Debug.Log(errorEventChannel);
            errorEventChannel.OnEventRaised += HandleError;
        }
        else
        {
            Debug.LogWarning("ErrorEventChannel is not assigned in C3Q1PersonController.");
        }
    }
    void HandleError(int errorType)
    {
        Debug.Log("Error raised: " + errorType);
        if (errorType == ErrorNumber)
        {
            popups.ForEach(popup => popup.SetActive(true));
        }

    }

    void OnDestroy()
    {
        errorEventChannel.OnEventRaised -= HandleError;
    }
}