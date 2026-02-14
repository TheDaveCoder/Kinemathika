using System.Collections.Generic;
using UnityEngine;

public enum QuadrantType
{
    TopLeft = 0,
    TopRight = 1,
    BottomLeft = 2,
    BottomRight = 3
}

public class SimulationController : MonoBehaviour
{
    [Header("Controller References")]
    [SerializeField] private VehicleDdController _vehicleController;
    [SerializeField] private SimUiDdController _uiController;

    [Header("Simulation Parameters")]
    [Tooltip("Speed of the vehicle in meters per second.")]
    [SerializeField] private float _vehicleSpeed = 5f;

    // Fixed length for one side of the square
    private const float SegmentLength = 100f;

    // Pre-defined Yaw sequences (kept here as it's part of the core simulation logic)
    private readonly Dictionary<QuadrantType, List<float>> QuadrantYawSequences = new Dictionary<QuadrantType, List<float>>()
    {
        { QuadrantType.TopLeft, new List<float> { 0f, 270f, 180f, 90f } },
        { QuadrantType.TopRight, new List<float> { 0f, 90f, 180f, 270f } },
        { QuadrantType.BottomLeft, new List<float> { 270f, 180f, 90f, 0f } },
        { QuadrantType.BottomRight, new List<float> { 90f, 180f, 270f, 0f } }
    };

    void OnEnable()
    {
        transform.GetComponentInParent<ModelControllerDd>().playingEventChannel.OnEventRaised += HandleSimulationStart;
    }

    private void HandleSimulationStart(DdPayload ddPayload)
    {
        StartSimulation(ddPayload.TotalDistance, (QuadrantType)ddPayload.Quadrant);
    }

    public void StartSimulation(float totalDistanceToTravel, QuadrantType quadrant)
    {
        if (_vehicleController == null || _uiController == null)
        {
            Debug.LogError("SimulationController missing required references (Vehicle or UI).");
            return;
        }

        // 1. Tell the UI/Tracking component to reset/initialize
        _uiController.InitializeSimulation(totalDistanceToTravel, quadrant, _vehicleController.transform.position);

        // 2. Generate the path segments
        List<DriveDirectionScenario> driveScenarios = GenerateDriveScenarios(totalDistanceToTravel, quadrant);

        // 3. Delegate the path execution to the VehicleController
        _vehicleController.ExecuteDrive(driveScenarios, _vehicleSpeed);

        Debug.Log($"Simulation started: {totalDistanceToTravel}m via {quadrant}.");
    }

    private List<DriveDirectionScenario> GenerateDriveScenarios(float totalDistance, QuadrantType quadrant)
    {
        List<DriveDirectionScenario> driveScenarios = new List<DriveDirectionScenario>();
        if (totalDistance <= 0) return driveScenarios;

        List<float> yaws = QuadrantYawSequences[quadrant];

        int fullSegments = (int)Mathf.Floor(totalDistance / SegmentLength);
        float remainderDistance = totalDistance % SegmentLength;
        int totalSegments = fullSegments;
        if (remainderDistance > 0) totalSegments++;

        for (int i = 0; i < totalSegments; i++)
        {
            float currentDistance = SegmentLength;
            float currentYaw = yaws[i % 4];

            if (i == totalSegments - 1 && remainderDistance > 0)
            {
                currentDistance = remainderDistance;
            }

            driveScenarios.Add(new DriveDirectionScenario { DirectionDistance = currentDistance, Yaw = currentYaw });
        }

        return driveScenarios;
    }
}
