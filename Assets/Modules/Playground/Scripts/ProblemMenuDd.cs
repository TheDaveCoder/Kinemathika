using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class ProblemMenuDd : MonoBehaviour
{
    [Header("Runtime References")]
    public PgArPlayController SimulationController;
    [Header("UI References")]
    [SerializeField] private TMP_InputField _distance;
    [SerializeField] private TMP_Dropdown _direction;
    [Header("Event Channels")]
    [SerializeField] private PlayingEventDdChannelSO _playingEventChannel;
    public void StartSimulation()
    {
        if (!float.TryParse(_distance.text, out float distanceInput))
        {
            SimulationController.InvalidInput("Speed");
            return;
        }
        // Reset Models
        DdPayload pgInputPayload = new DdPayload(distanceInput, (DdDirection)_direction.value);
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
