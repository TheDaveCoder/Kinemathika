using System.Collections;
using TMPro;
using UnityEngine;

//Tracks the distance moved by the Q5PersonMove object and displays it.
public class Q7DistanceTracker : MonoBehaviour
{
    [SerializeField] public TMP_Text textGO;
    [SerializeField] private Q7PersonMove personMove;

    [Header("Timer Settings")]
    [SerializeField, Min(0f)] public float timeScale = 1f;
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private ModelController modelController;
    private Vector3 _lastPosition;
    private Vector3 _initialPosition;
    private float _trackedDistanceMeters;
    private bool _isTracking = false;
    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person
    float answer = 0f;

    // Initializes positions and subscribes to the event channel.
    private void Start()
    {   
        constantMultiplier *= modelController.GetComponent<Transform>().localScale.x;
        // Ensure personMove is assigned in the inspector 
        if (personMove != null)
        {
            // Initialize positions
            _initialPosition = personMove.transform.position; // Store initial position
            _lastPosition = _initialPosition;
            _trackedDistanceMeters = 0f;
        }
        // Subscribe to the event channel to start tracking when the event is raised
        if (modelController)
        {
            modelController.playingEventChannel.OnEventRaised += StartTracking;
        }
    }
    // Updates the tracked distance each frame while tracking is active.
    private void Update()
    {
        if (personMove != null && _isTracking)
        {
            //
            Vector3 currentPosition = personMove.transform.position;
            float distanceThisFrame = Vector3.Distance(_lastPosition, currentPosition);
            _trackedDistanceMeters += distanceThisFrame / constantMultiplier;
            _lastPosition = currentPosition;
            
            if (_trackedDistanceMeters >= answer)
            {
                _trackedDistanceMeters = answer; // Prevent negative distance
            }

            textGO.text = _trackedDistanceMeters.ToString("F2") + " m";
        }
    }

    public void SetDisplay(float value)
    {
        textGO.text = value.ToString("F2") + " m";
    }
    // Starts tracking distance when the event is raised.
    // The answer parameter is not used in this context but can be utilized for further logic if
    private void StartTracking(float answer)
    {
        _trackedDistanceMeters = 0f;
        this.answer = answer;
        _isTracking = true;
        if (personMove != null)
        {
            _lastPosition = _initialPosition; // Always start from the same point
        }
        textGO.text = "0.00 m";
    }
    //
    // public void ResetDistance()
    // {
    //     _trackedDistanceMeters = 0f;
    //     _isTracking = false;
    //     if (personMove != null)
    //     {
    //         _lastPosition = _initialPosition; // Reset to initial position
    //     }
    //     textGO.text = "0.00 m";
    // }

    // Optional: Compare tracked distance to user input with a tolerance
    public bool IsDistanceMatch(float userInput, float tolerance = 0.1f)
    {
        return Mathf.Abs(_trackedDistanceMeters - userInput) <= tolerance;
    }
    
    public void StopTracking()
    {
        _isTracking = false;
    }
}