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
    [Header("Canvas References")]
    [SerializeField] private GameObject _simulationControls;
    [SerializeField] private GameObject _menuModal;
    [SerializeField] private GameObject _problemMenu;
    [SerializeField] private GameObject _invalidAnswerModal;
    [Header("Input Groups")]
    [SerializeField] private List<InputGroup> _inputGroups;
    private Dictionary<string, GameObject> _inputGroupDict = new Dictionary<string, GameObject>();
    private string _playgroundId;
    private void Awake()
    {
        // Setup model connector dictionary
        foreach (var group in _inputGroups)
        {
            if (!_inputGroupDict.ContainsKey(group.PlaygroundId))
            {
                _inputGroupDict.Add(group.PlaygroundId, group.InputGroupPrefab);
            }
        }
    }

    private void OnEnable()
    {
        _arPmChannel.OnEventRaised += HandlePlayController;
        // Setup proper input group
        _playgroundId = PlayerPrefs.GetString("playground-id-playing");
        if (_inputGroupDict.ContainsKey(_playgroundId))
        {
            var gameObjectCopy = Instantiate(_inputGroupDict[_playgroundId], _problemMenu.transform);
            var rectTransform = gameObjectCopy.GetComponent<RectTransform>();
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            if (_playgroundId == "Playground/C101")
            {
                gameObjectCopy.GetComponent<ProblemMenuDd>().SimulationController = this;
            }
            else if (_playgroundId == "Playground/C102")
            {
                gameObjectCopy.GetComponent<ProblemMenuSv>().SimulationController = this;
            }
            else if (_playgroundId == "Playground/C103")
            {
                gameObjectCopy.GetComponent<ProblemMenuAc>().SimulationController = this;
            }
        }
        else
        {
            Debug.LogWarning($"AR Simulation Controller: No model connector found for playground ID: {_playgroundId}.");
            ExitModule();
        }
    }

    private void OnDestroy()
    {
        _arPmChannel.OnEventRaised -= HandlePlayController;
    }

    private void HandlePlayController()
    {
        _simulationControls.SetActive(true);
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
        _simulationControls.SetActive(false);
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
    public void InvalidInput(string inputName)
    {
        Debug.Log($"Simulation Controller: Invalid input for {inputName}");
        HandleCloseProbMenu();
        _invalidAnswerModal.SetActive(true);
    }
    // Handle Reset
    public void HandleReset()
    {
        _arPlacementController.ResetModel();
    }
}

[System.Serializable]
public class InputGroup
{
    public string PlaygroundId;
    public GameObject InputGroupPrefab;
}