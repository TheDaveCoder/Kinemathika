using System;
using System.Threading;
using TMPro;
using UnityEngine;

public class SimUiSvController : MonoBehaviour
{
    [SerializeField] private SimSvController _simSvController;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _distanceText;
    [SerializeField] private TMP_Text _speedText;
    private float simulationMultiplier = 1f;
    private float startTime = 0f;
    private float timeLimit = 0f;
    private float speed = 0f;
    private string direction = null;
    private bool timerRunning = false;

    void OnEnable()
    {
        if (_simSvController != null)
        {
            simulationMultiplier = _simSvController.SimulationMultiplier;
        }
    }
    void Update()
    {
        if (timerRunning)
        {
            float elapsedTime = Time.time - startTime;
            UpdateUi(elapsedTime);
            if (elapsedTime >= timeLimit)
            {
                UpdateUiDistance(Mathf.Floor(elapsedTime));
                StopTimer();
            }
        }
    }
    public void StartSimulation(float distance, SvDirection direction, int time)
    {
        this.direction = MapDirections(direction);
        timeLimit = time;
        speed = distance / time;
        UpdateUiSpeed();
        StartTimer();
    }
    public void StopSimulation()
    {
        _simSvController.StopSimulation();
    }

    // Utility
    private void StartTimer()
    {
        // Start timer
        timerRunning = true;
        startTime = Time.time;
    }

    private void StopTimer()
    {
        timerRunning = false;
        StopSimulation();
    }

    private void UpdateUiSpeed()
    {
        _speedText.text = $"v = {speed:000.00}m/s {direction}";
    }

    private void UpdateUi(float elapsedTime)
    {
        // Update time
        UpdateUiTime(elapsedTime);
        // Update distance travelled
        UpdateUiDistance(elapsedTime);
    }

    private void UpdateUiTime(float elapsedTime)
    {
        int totalSeconds = (int)elapsedTime;

        // Calculate components
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        // Format the output
        _timerText.text = $"{hours:00}h:{minutes:00}m:{seconds:00}s";
    }

    private void UpdateUiDistance(float elapsedTime)
    {
        float distanceTravelled = speed * elapsedTime * simulationMultiplier;
        _distanceText.text = $"d = {distanceTravelled / simulationMultiplier:000.00}m";
    }

    private string MapDirections(SvDirection direction)
    {
        switch (direction)
        {
            case SvDirection.North:
                return "North";
            case SvDirection.East:
                return "East";
            case SvDirection.South:
                return "South";
            case SvDirection.West:
                return "West";
            default:
                return "North";
        }
    }
}
