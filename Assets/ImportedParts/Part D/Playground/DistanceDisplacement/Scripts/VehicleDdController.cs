using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System; // For Action/Events

// Define the required data for each segment of the drive (Keep this accessible)
public class DriveDirectionScenario
{
    public float DirectionDistance;
    public float Yaw;
}

public class VehicleDdController : MonoBehaviour // Renamed from VehicleDdController
{
    [Header("Vehicle Settings")]
    [Tooltip("Visual pause between turns.")]
    [SerializeField] private float _turnPauseDuration = 0.1f;

    // --- EVENTS (Communication to SimulationUIController) ---
    // Notifies how much distance was traveled this frame for live tracking
    public event Action<float> OnDistanceTraveled;

    // Notifies when the entire path execution is complete
    public event Action OnSimulationCompleted;

    
    public void ExecuteDrive(List<DriveDirectionScenario> driveScenarios, float vehicleSpeed)
    {
        StopAllCoroutines();
        if (driveScenarios.Count == 0) return;

        // Start the driving coroutine with the instructions
        StartCoroutine(StartDriving(driveScenarios, vehicleSpeed));
    }

    private IEnumerator StartDriving(List<DriveDirectionScenario> driveScenarios, float vehicleSpeed)
    {
        // Outer Loop: Iterates through each pre-calculated path segment
        foreach (DriveDirectionScenario driveScenario in driveScenarios)
        {
            // 1. Set the vehicle's rotation immediately
            transform.rotation = Quaternion.Euler(0f, driveScenario.Yaw, 0f);

            float distanceTraveledInSegment = 0f;

            // Inner Loop: Moves the vehicle over multiple frames
            while (distanceTraveledInSegment < driveScenario.DirectionDistance)
            {
                // Calculate distance to move this frame (Speed * Time)
                float moveDistance = vehicleSpeed * Time.deltaTime; // Use the passed-in speed

                // Ensure we don't overshoot the target distance for this segment
                if (distanceTraveledInSegment + moveDistance > driveScenario.DirectionDistance)
                {
                    moveDistance = driveScenario.DirectionDistance - distanceTraveledInSegment;
                }

                // Apply the movement in the car's forward direction
                transform.Translate(Vector3.forward * moveDistance);

                // *** CORE RESPONSIBILITY: REPORT MOVEMENT ***
                OnDistanceTraveled?.Invoke(moveDistance); 

                // Update cumulative distance traveled in segment
                distanceTraveledInSegment += moveDistance;

                // Pause the coroutine until the next frame (Yield)
                yield return null;
            }

            // Wait briefly before the next turn/segment starts
            if (_turnPauseDuration > 0)
            {
                yield return new WaitForSeconds(_turnPauseDuration);
            }
        }

        OnSimulationCompleted?.Invoke();
    }
}