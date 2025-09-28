using UnityEngine;
using TMPro;

public class C2Q51CountUpTimer : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI timeLabel;

    [Header("Timer Settings")]
    [SerializeField, Min(0f)] public float timeScale = 1f;
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Person Reference & Conditions")]
    [SerializeField] private Transform personRef; // Assign the Person GameObject here
    [SerializeField] public float targetDistanceMeters = 200f; // e.g. 1000m
    [SerializeField] public float constantMultiplier = 0.3f; // Match your movement logic

    private Vector3 _startPersonPos;
    private double _elapsedSimSeconds = 0.0;
    private bool _isTracking = false;

    private void Start()
    {
        if (personRef)
        {
            _startPersonPos = personRef.position;
        }
    }

    private void Update()
    {
        if (!_isTracking) return;
        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        _elapsedSimSeconds += dt * timeScale;
        UpdateLabel(_elapsedSimSeconds);

        // Stop timer when jogger reaches the target distance
        float distTravelled = Vector3.Distance(_startPersonPos, personRef.position) / constantMultiplier;
        if (distTravelled >= targetDistanceMeters)
        {
            StopTimer();
            timeLabel.color = Color.green;
        }
    }

    public void UpdateLabel(double seconds)
    {
        if (!timeLabel) return;
        int total = Mathf.FloorToInt((float)seconds);
        int h = total / 3600;
        int m = (total % 3600) / 60;
        int s = total % 60;

        timeLabel.text = $"{h:00}:{m:00}:{s:00}";
    }

    // ---------------- PUBLIC API ----------------

    public void ConfigureAndStartUp(float targetDistance, bool startNow = true)
    {
        targetDistanceMeters = targetDistance;
        ResetTimerTo(0, 0);
        timeLabel.color = Color.red;
        if (personRef) _startPersonPos = personRef.position;
        if (startNow) StartTimer();
    }

    public void StartTimer() => _isTracking = true;

    public void StopTimer()
    {
        _isTracking = false;
        RefreshLabelFinal(true);
    }

    public void ResetTimerTo(int minutes, int seconds)
    {
        long baseSec = (long)Mathf.Max(0, minutes) * 60L + Mathf.Max(0, seconds);
        _elapsedSimSeconds = baseSec;
        UpdateLabel(_elapsedSimSeconds);
        if (timeLabel) timeLabel.color = Color.white;
    }

    public void RefreshLabelFinal(bool roundToNearestSecond = true)
    {
        double display = roundToNearestSecond
            ? System.Math.Round(_elapsedSimSeconds, 0, System.MidpointRounding.AwayFromZero)
            : _elapsedSimSeconds;
        UpdateLabel(display);
    }

        public double GetElapsedSeconds()
    {
        return _elapsedSimSeconds;
    }
}