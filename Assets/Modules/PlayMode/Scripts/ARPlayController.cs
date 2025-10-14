using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;
using TMPro;

public class ARPlayController : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private LevelHandle _levelHandle;
    [SerializeField] private ARPlacementController _arPlacementController;
    [SerializeField] private GameplaySystem _gameplaySystem;
    [Header("Asset References")]
    [SerializeField] private ArControlModeChannel _arCmChannel;
    [SerializeField] private ArPlayModeChannel _arPmChannel;
    [SerializeField] private PlayingEventChannelSO _playingEventChannelIdeal;
    [SerializeField] private PlayingEventChannelSO _playingEventChannelUI;
    [SerializeField] private ErrorEventChannelSO _errorEventChannel;
    [Header("Canvas References")]
    [SerializeField] private GameObject _uiControls;
    [SerializeField] private GameObject _menuModal;
    [SerializeField] private GameObject _problemMenu;
    [SerializeField] private GameObject _invalidAnswerModal;
    [Header("Question References")]
    [SerializeField] private TMP_Text _progressText;
    [SerializeField] private RectTransform _progressBar;
    [SerializeField] private TMP_Text _problemDesc;
    [SerializeField] private TMP_InputField _userAnswer;
    // Question State
    public bool IsLastQuestion => _currentQuestion == _totalQuestions;
    private int _totalQuestions = 0;
    private int _currentQuestion = 0;
    private string _currentQuestionDesc;
    private float _currentQuestionAnswer;
    private void OnEnable()
    {
        _arPmChannel.OnEventRaised += HandlePlayController;
        _errorEventChannel.OnEventRaised += HandleError;
        _totalQuestions = _levelHandle.TotalQuestions;
        // Initialize
        NextQuestionState();
    }

    private void OnDestroy()
    {
        _arPmChannel.OnEventRaised -= HandlePlayController;
        _errorEventChannel.OnEventRaised -= HandleError;
    }

    private void HandlePlayController()
    {
        _uiControls.SetActive(true);
        Debug.Log("Play Controller: Currently in play mode!");
    }

    private void HandleError(int errorCode)
    {
        _gameplaySystem.IncrementAttempts();
        _initConnector.PlaySoundChannel.RaiseEvent("wrong");
    }

    // Utility Functions
    // ---------------------------
    public void NextQuestionState()
    {
        _currentQuestion++;
        _currentQuestionDesc = _levelHandle.CurrentQuestion.question;
        _currentQuestionAnswer = _levelHandle.CurrentQuestion.answer;
        SetQuestionUiValues();
    }
    public void ExitModule()
    {
        _levelHandle.ExitAR();
        _initConnector.SwitchToChannel.RaiseEvent(
            new SwitchPayload(
                "home",
                "playmode"
            )
        );
    }
    private void SetQuestionUiValues()
    {
        Debug.Log("AR Play Controller: Setting Question UI Values...");
        // Progress Text
        string newProgressText = _progressText.text;
        newProgressText = newProgressText.Replace("%PROG%", _currentQuestion.ToString());
        newProgressText = newProgressText.Replace("%TOTAL%", _totalQuestions.ToString());
        _progressText.text = newProgressText;
        // Progress Bar
        float progressRatio = _currentQuestion / _totalQuestions;
        Vector3 newScale = _progressBar.localScale;
        newScale.x = progressRatio;
        _progressBar.localScale = newScale;
        // Question Description
        _problemDesc.text = _currentQuestionDesc;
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
    // Handle Play
    public void HandlePlay()
    {
        string input = _userAnswer.text.Trim();
        // Check if input is empty
        if (string.IsNullOrEmpty(input))
        {
            Debug.Log("Answer Empty!");
            return;
        }
        // Try to parse the input to a float
        if (!float.TryParse(input, out float parsedValue))
        {
            Debug.Log("Oops! That doesn’t look like a number. Try again.");
            HandleCloseProbMenu();
            _invalidAnswerModal.SetActive(true);
            return;
        }
        // Reset Models
        HandleReset();
        StartCoroutine(DelayPlay(() =>
        {
            // Raise events
            Debug.Log("Attempted Answer: " + parsedValue);
            HandleCloseProbMenu();
            _playingEventChannelIdeal.RaiseEvent(_currentQuestionAnswer);
            _playingEventChannelUI.RaiseEvent(parsedValue);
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
