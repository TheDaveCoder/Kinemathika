using System;
using UnityEngine;

public class GameplaySystem : MonoBehaviour
{
    [Header("Game Event Channels")]
    [SerializeField] private FinishedEventChannelSO _finishedEventChannel;
    [Header("Other System References")]
    [SerializeField] private GameStateManager _gameStateManager;
    [SerializeField] private LevelHandle _levelHandle;
    [SerializeField] private ARPlayController _arPlayController;
    [SerializeField] private ARPlacementController _arPlacementController;
    // Stat fields
    private DateTime _startDateTime;
    private int _totalAttempts;
    private void Awake()
    {
        _startDateTime = DateTime.UtcNow;
        _totalAttempts = 1;
    }
    private void OnEnable()
    {
        _finishedEventChannel.OnEventRaised += HandleGameFinished;
    }

    private void HandleGameFinished()
    {
        if (!_arPlayController.IsLastQuestion)
        {
            // Open Answer Correct Modal
            Debug.Log("Gameplay System: Answer Correct! Moving to next question...");
            _gameStateManager.HandleQuestionCompleted(() =>
            {
                // Progress other systems to next question
                _levelHandle.NextQuestion();
                _arPlayController.NextQuestionState();
                _arPlacementController.NextQuestionState();
                _arPlayController.HandleOpenProbMenu();
            });
            return;
        }
        Debug.Log("Gameplay System: Answer Correct!");
        _gameStateManager.HandleProblemCompleted(_startDateTime, _totalAttempts);
    }

    // Public Methods
    // -------------------------------
    public void IncrementAttempts()
    {
        _totalAttempts++;
    }
}
