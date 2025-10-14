using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;
using TMPro;

public class PgArPlayController : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private PlaygroundHandle _pgHandle;
    [SerializeField] private PgArPlacementController _arPlacementController;
    [Header("Asset References")]
    [SerializeField] private ArControlModeChannel _arCmChannel;
    [SerializeField] private ArPlayModeChannel _arPmChannel;
    [SerializeField] private PlayingEventChannelSO_Playground _playingEventChannel;
    [Header("Canvas References")]
    [SerializeField] private GameObject _uiControls;
    [SerializeField] private GameObject _menuModal;
    [SerializeField] private GameObject _problemMenu;
    [SerializeField] private GameObject _invalidAnswerModal;
    [Header("Question References")]
    [SerializeField] private TMP_InputField _initialVelocity;
    [SerializeField] private TMP_InputField _acceleration;
    [SerializeField] private TMP_InputField _duration;

    private void OnEnable()
    {
        _arPmChannel.OnEventRaised += HandlePlayController;
    }

    private void OnDestroy()
    {
        _arPmChannel.OnEventRaised -= HandlePlayController;
    }

    private void HandlePlayController()
    {
        _uiControls.SetActive(true);
        Debug.Log("Play Controller: Currently in play mode!");
    }

    // Utility Functions
    // ---------------------------
    public void ExitModule()
    {
        _pgHandle.ExitAR();
    }
    // Handle Clicks
    // ---------------------------
    // Open Menu
    public void HandleOpenMenu()
    {
        _menuModal.SetActive(true);
    }

    // Close Menu
    public void HandleCloseMenu()
    {
        _menuModal.SetActive(false);
    }

    // Adjust Model
    public void HandleArAdjust()
    {
        HandleCloseMenu();
        _uiControls.SetActive(false);
        _arCmChannel.RaiseEvent();
    }

    // Exit Early
    public void HandleExitEarly()
    {
        _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload(
            "modal_action",
            "Exit Early",
            "Are you sure you want to exit the simulation? Your progress will not be saved.",
            () =>
            {
                ExitModule();
            }
        ));
    }

    // Open Problem Info
    public void HandleOpenProbMenu()
    {
        _problemMenu.SetActive(true);
    }
    // Close Problem Info
    public void HandleCloseProbMenu()
    {
        _problemMenu.SetActive(false);
    }
    // Close invalid answer modal
    public void HandleCloseInvalidModal()
    {
        _invalidAnswerModal.SetActive(false);
    }
    private void InvalidInput(string inputName)
    {
        Debug.Log($"Simulation Controller: Invalid input for {inputName}");
        HandleCloseProbMenu();
        _invalidAnswerModal.SetActive(true);
    }
    // Handle Play
    public void HandlePlay()
    {
        if (!float.TryParse(_initialVelocity.text.Trim(), out float inputVelocity))
        {
            InvalidInput("Initial Velocity");
            return;
        }
        if (!float.TryParse(_acceleration.text, out float inputAcceleration))
        {
            InvalidInput("Acceleration");
            return;
        }
        if (!float.TryParse(_duration.text, out float inputDuration))
        {
            InvalidInput("Duration");
            return;
        }
        // Reset Models
        PlaygroundInputData pgInputPayload = new PlaygroundInputData
        {
            velocity = inputVelocity,
            acceleration = inputAcceleration,
            time = inputDuration
        };
        HandleReset();
        StartCoroutine(DelayPlay(() =>
        {
            // Raise events
            _playingEventChannel.RaiseEvent(pgInputPayload);
            HandleCloseProbMenu();

        }));
    }
    // Handle Reset
    public void HandleReset()
    {
        _arPlacementController.ResetModel();
    }

    private IEnumerator DelayPlay(Action action = null)
    {
        yield return new WaitForSeconds(0.25f);
        action?.Invoke();
    }
}
