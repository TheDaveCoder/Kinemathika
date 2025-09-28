using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;

public class ARPlayController : MonoBehaviour
{
    [Header("Asset References")]
    [SerializeField] private ArControlModeChannel ArCmChannel;
    [SerializeField] private ArPlayModeChannel ArPmChannel;
    [Header("Canvas References")]
    [SerializeField] private GameObject HiddenControls;
    private void OnEnable()
    {
        ArPmChannel.OnEventRaised += HandlePlayController;
    }

    private void OnDestroy()
    {
        ArPmChannel.OnEventRaised -= HandlePlayController;
    }

    private void HandlePlayController()
    {
        HiddenControls.SetActive(true);
        Debug.Log("Play Controller: Currently in play mode!");
    }

    // Handle Clicks
    public void HandleArAdjust()
    {
        HiddenControls.SetActive(false);
        ArCmChannel.RaiseEvent();
    }
}
