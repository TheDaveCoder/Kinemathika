using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class ProblemMenuAc : MonoBehaviour
{
    [Header("Runtime References")]
    public PgArPlayController SimulationController;
    [Header("UI References")]
    [SerializeField] private TMP_InputField _initialVelocity;
    [SerializeField] private TMP_InputField _acceleration;
    [SerializeField] private TMP_InputField _duration;
    [Header("Event Channels")]
    [SerializeField] private PlayingEventChannelSO_Playground _playingEventChannel;
    public void StartSimulation()
    {
        if (!float.TryParse(_initialVelocity.text.Trim(), out float inputVelocity))
        {
            SimulationController.InvalidInput("Initial Velocity");
            return;
        }
        if (!float.TryParse(_acceleration.text, out float inputAcceleration))
        {
            SimulationController.InvalidInput("Acceleration");
            return;
        }
        if (!float.TryParse(_duration.text, out float inputDuration))
        {
            SimulationController.InvalidInput("Duration");
            return;
        }
        // Reset Models
        PlaygroundInputData pgInputPayload = new PlaygroundInputData
        {
            velocity = inputVelocity,
            acceleration = inputAcceleration,
            time = inputDuration
        };
        SimulationController.HandleReset();
        StartCoroutine(DelayPlay(() =>
        {
            // Raise events
            _playingEventChannel.RaiseEvent(pgInputPayload);
            SimulationController.HandleCloseProbMenu();
        }));
    }
    public void CloseMenu()
    {
        SimulationController.HandleCloseProbMenu();
    }

    private IEnumerator DelayPlay(Action action = null)
    {
        yield return new WaitForSeconds(0.25f);
        action?.Invoke();
    }
}
