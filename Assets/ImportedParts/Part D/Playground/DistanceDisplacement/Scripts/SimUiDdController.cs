using System.Collections.Generic;
using UnityEngine;
using TMPro;

// The enum and DriveDirectionScenario class should be accessible (e.g., in a separate namespace/file)

public class SimUiDdController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text _distanceText;
    [SerializeField] private TMP_Text _displacementText;

    [Header("Controller References")]
    [Tooltip("The script attached to the vehicle GameObject.")]
    [SerializeField] private VehicleDdController _vehicleController;

    // Fixed length for one side of the square
    private const float SegmentLength = 100f;

    // Tracking variables (now private to this class)
    private float _currentTotalDistanceTravelled = 0f;
    private float _totalDistanceRequested = 0f;
    private QuadrantType _currentQuadrant;
    private Vector3 _startPosition;

    // Yaw Sequence Lookup (Needed for final mathematical displacement calculation)
    private readonly Dictionary<QuadrantType, List<float>> QuadrantYawSequences = new Dictionary<QuadrantType, List<float>>()
    {
        // ... (Include the full dictionary here)
        { QuadrantType.TopLeft, new List<float> { 0f, 270f, 180f, 90f } },
        { QuadrantType.TopRight, new List<float> { 0f, 90f, 180f, 270f } },
        { QuadrantType.BottomLeft, new List<float> { 90f, 180f, 270f, 0f } },
        { QuadrantType.BottomRight, new List<float> { 270f, 180f, 90f, 0f } }
    };

    private void OnEnable()
    {
        if (_vehicleController != null)
        {
            _vehicleController.OnDistanceTraveled += UpdateDistanceTraveled;
            _vehicleController.OnSimulationCompleted += FinalizeSimulation;
        }
    }

    private void OnDisable()
    {
        if (_vehicleController != null)
        {
            _vehicleController.OnDistanceTraveled -= UpdateDistanceTraveled;
            _vehicleController.OnSimulationCompleted -= FinalizeSimulation;
        }
    }

    /// <summary>
    /// Called by the SimulationController to start tracking and initialize UI.
    /// </summary>
    public void InitializeSimulation(float totalDistance, QuadrantType quadrant, Vector3 vehicleStartPosition)
    {
        _totalDistanceRequested = totalDistance;
        _currentQuadrant = quadrant;
        _startPosition = vehicleStartPosition;
        _currentTotalDistanceTravelled = 0f;
        UpdateUI(0f, 0f);
    }

    // --- EVENT HANDLERS (Tracking and Live UI Updates) ---

    private void UpdateDistanceTraveled(float distanceDelta)
    {
        _currentTotalDistanceTravelled += distanceDelta;

        // Calculate live displacement based on the Vehicle's current position
        Vector3 currentDisplacementVector = _vehicleController.transform.position - _startPosition;
        UpdateUI(_currentTotalDistanceTravelled, currentDisplacementVector.magnitude);
    }

    private void FinalizeSimulation()
    {
        // 1. Calculate the final, mathematically precise displacement
        Vector3 finalDisplacementVector = CalculateFinalDisplacement(_totalDistanceRequested, _currentQuadrant);
        float finalDisplacementMagnitude = finalDisplacementVector.magnitude;

        // 2. Final UI update
        UpdateUI(_currentTotalDistanceTravelled, finalDisplacementMagnitude, true);
    }

    // --- CALCULATION LOGIC (Stays here as it's data processing) ---

    private Vector3 CalculateFinalDisplacement(float totalDistance, QuadrantType quadrant)
    {
        // (Include the full math logic from the previous response here)
        Vector3 finalDisplacement = Vector3.zero;
        if (totalDistance <= 0) return finalDisplacement;

        float effectiveDistance = totalDistance % 400f;
        if (effectiveDistance == 0f && totalDistance > 0f) return Vector3.zero;

        List<float> yaws = QuadrantYawSequences[quadrant];
        int remainingSegments = (int)Mathf.Ceil(effectiveDistance / SegmentLength);

        for (int i = 0; i < remainingSegments; i++)
        {
            float length = SegmentLength;
            if (i == remainingSegments - 1)
            {
                length = effectiveDistance - (i * SegmentLength);
            }

            float yawDeg = yaws[i];
            float yawRad = yawDeg * Mathf.Deg2Rad;

            float dx = length * Mathf.Sin(yawRad);
            float dz = length * Mathf.Cos(yawRad);

            finalDisplacement += new Vector3(dx, 0f, dz);
        }

        return finalDisplacement;
    }

    // --- UI LOGIC ---

    private void UpdateUI(float distance, float displacement, bool isFinal = false)
    {
        if (_distanceText != null)
        {
            _distanceText.text = $"Distance: {distance:F2} m";
        }

        if (_displacementText != null)
        {
            string prefix = isFinal ? "Displacement: " : "Displacement: ";
            _displacementText.text = $"{prefix}{displacement:F2} m";
        }
    }
}