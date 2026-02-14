using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class ProblemMenuSv : MonoBehaviour
{
    [Header("Runtime References")]
    public PgArPlayController SimulationController;
    [Header("UI References")]
    [SerializeField] private TMP_InputField _distance;
    [SerializeField] private TMP_Dropdown _direction;
    [SerializeField] private TMP_InputField _time;
    [Header("Event Channels")]
    [SerializeField] private PlayingEventSvChannelSO _playingEventChannel;
    public void StartSimulation()
    {
        if (!float.TryParse(_distance.text, out float distanceInput))
        {
            SimulationController.InvalidInput("Distance");
            return;
        }
        if (!int.TryParse(_time.text, out int timeInput))
        {
            SimulationController.InvalidInput("Time");
            return;
        }
        // Reset Models
        SvPayload pgInputPayload = new SvPayload(distanceInput, (SvDirection)_direction.value, timeInput);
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
