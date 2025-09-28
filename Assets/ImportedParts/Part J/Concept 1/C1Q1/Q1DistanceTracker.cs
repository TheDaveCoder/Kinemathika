using System.Collections;
using TMPro;
using UnityEngine;

public class Q1DistanceTracker : MonoBehaviour
{
    [SerializeField] public TMP_Text textGO;
    [SerializeField] private Q1PersonMove personMove;

    [SerializeField] private ModelController modelController;
    private Vector3 _lastPosition;
    private Vector3 _initialPosition;
    private float _trackedDistanceMeters;
    private bool _isTracking = false;
    
    [Header("Tracking Settings")]
    [SerializeField, Min(0f)] public float timeScale = 1f; 
    [SerializeField] float constantMultiplier = 0.3f; 
    float answer = 0f;
    float tolerance = 0.01f; // Tolerance for floating point comparison

    private void Start()
    {   
        constantMultiplier *= modelController.GetComponent<Transform>().localScale.x; // Adjust based on model scale
        if (personMove != null)
        {
            _initialPosition = personMove.transform.position;
            _lastPosition = _initialPosition;
            _trackedDistanceMeters = 0f;
        }
        if (modelController)
        {
            modelController.playingEventChannel.OnEventRaised += StartTracking;
        }
    }

    private void Update()
    {
        if (personMove != null && _isTracking)
        {
            Vector3 currentPosition = personMove.transform.position;
            float distanceThisFrame = Vector3.Distance(_lastPosition, currentPosition);

            _trackedDistanceMeters += distanceThisFrame / constantMultiplier; 
            _lastPosition = currentPosition;
            
            // If we're very close to the answer value, snap to it exactly
            if (Mathf.Abs(_trackedDistanceMeters - answer) < tolerance)
            {
                _trackedDistanceMeters = answer;
            }
            else if (_trackedDistanceMeters >= answer)
            {
                _trackedDistanceMeters = answer; // Cap at the answer value
            }

            UpdateDisplayText();
        }
    }

    // New method to ensure consistent text formatting
    private void UpdateDisplayText()
    {
        // For exact values, ensure we display them exactly
        if (IsExactValue(_trackedDistanceMeters))
        {
            int intValue = Mathf.RoundToInt(_trackedDistanceMeters);
            textGO.text = intValue + ".00 m";
        }
        else
        {
            textGO.text = _trackedDistanceMeters.ToString("F2") + " m";
        }
    }

    // Helper to check if a value is very close to an integer
    private bool IsExactValue(float value)
    {
        return Mathf.Abs(value - Mathf.Round(value)) < tolerance;
    }

    public void SetDisplay(float value)
    {
        _trackedDistanceMeters = value;
        UpdateDisplayText();
    }

    public bool IsDistanceMatch(float userInput, float tolerance = 0.2f)
    {
        return Mathf.Abs(_trackedDistanceMeters - userInput) <= tolerance;
    }

    private void StartTracking(float answer)
    {
        _trackedDistanceMeters = 0f;
        this.answer = answer;
        _isTracking = true;
        if (personMove != null)
        {
            _lastPosition = _initialPosition;
        }
        textGO.text = "0.00 m";
    }
    
    public void StopTracking()
    {
        _isTracking = false;
        
        // Ensure exact display when stopping
        if (Mathf.Abs(_trackedDistanceMeters - answer) < tolerance)
        {
            _trackedDistanceMeters = answer;
            UpdateDisplayText();
        }
        
        // Force exact display for special cases
        if (answer == 130f)
        {
            _trackedDistanceMeters = 130f;
            textGO.text = "130.00 m";
        }
    }
    
    // Added from C2Q4CountUpTimer - allows external scripts to get the timeScale value
    public float GetTimeScale() => timeScale;
}