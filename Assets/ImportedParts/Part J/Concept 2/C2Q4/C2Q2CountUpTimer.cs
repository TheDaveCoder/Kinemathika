using UnityEngine;
using TMPro;
using Unity.Mathematics;

public class C2Q2CountUpTimer : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI timeLabel;

    [Header("Timer Settings")]
    [Tooltip("How many simulated seconds pass per real second. 1 = real-time, 2 = twice as fast, 0.5 = half speed.")]
    [SerializeField, Min(0f)] private float timeScale = 1f;

    [Tooltip("Count even if Time.timeScale is changed (ignores pause).")]
    [SerializeField] private bool useUnscaledTime = true;

    [Header("Car Reference & Conditions")]
    [SerializeField] private Transform carRef;          // car transform to track
    [SerializeField] private float targetTimeSeconds;   // example: 4s
    [SerializeField] private float targetDistanceMeters; // example: 10m

    [Header("Tick Mode")]
    [SerializeField] private bool tickInFixed = true; // true = Timer is advanced from FixedUpdate calls

    private Vector3 _startCarPos;

    private double _elapsedSimSeconds = 0.0;
    private bool _running = false;

    private float answer = 0f;

    private void Update()
    {
        // If timer is driven by physics, do nothing in Update to avoid double counting
        if (tickInFixed) return;

        if (!_running) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        _elapsedSimSeconds += dt * timeScale;
        UpdateLabel(_elapsedSimSeconds);

        CheckConditions();
    }
    public float GetTimeScale() => timeScale;
    // public double GetElapsedSimSeconds() => _elapsedSimSeconds;
    public float GetTargetTimeSeconds() => targetTimeSeconds;

    private void UpdateLabel(double seconds)
    {
        if (!timeLabel) return;

        int total = Mathf.FloorToInt((float)seconds);
        int h = total / 3600;
        int m = (total % 3600) / 60;
        int s = total % 60;

        timeLabel.text = $"{h:00}:{m:00}:{s:00}";
    }

    private void CheckConditions()
    {
        if (!carRef) return;

        float elapsed = (float)_elapsedSimSeconds;
        float distTravelled = Vector3.Distance(_startCarPos, carRef.position);
        Debug.Log("Elapsed:" + elapsed);
        Debug.Log("TargetDistanceMeters:" + targetDistanceMeters);


        // if (math.round(elapsed) == math.round(targetTimeSeconds) && math.round(targetDistanceMeters) == math.round(distTravelled))
        // {
        //     // Car reached the target distance in the target time
        //     timeLabel.color = Color.green;
        // }

    }

    // ---------------- PUBLIC API ----------------

    public void ConfigureAndStartUp(int startHours, int startMinutes, int startSeconds,
                                    float answer, bool startNow = true)
    {
        this.answer = answer;
        ResetTimerTo(startHours, startMinutes, startSeconds);
        timeLabel.color = Color.red;
        if (carRef) _startCarPos = carRef.position;
        if (startNow) StartTimer();
    }

    public void StartTimer() => _running = true;
    // Replace your existing StopTimer() with this exact method (same name/signature)
    public void StopTimer()
    {
        _running = false;
        // Force the HUD to show the final value *now*
        RefreshLabelFinal(roundToNearestSecond: true);
    }


    public void ResetTimerTo(int hours, int minutes, int seconds)
    {
        long baseSec = (long)Mathf.Max(0, hours) * 3600L
                     + (long)Mathf.Max(0, minutes) * 60L
                     + Mathf.Max(0, seconds);
        _elapsedSimSeconds = baseSec;
        UpdateLabel(_elapsedSimSeconds);

        if (timeLabel) timeLabel.color = Color.white; // reset color
    }

    public void SetTimeScale(float scale) => timeScale = Mathf.Max(0f, scale);
    public double GetElapsedSimSeconds() => _elapsedSimSeconds;

    // Add this method so physics can drive the timer
    public void TickFixed(float dt)
    {
        if (!_running) return;
        _elapsedSimSeconds += dt * timeScale;
        UpdateLabel(_elapsedSimSeconds);
    }

    // Add this new method
    public void RefreshLabelFinal(bool roundToNearestSecond = true)
    {
        // When we stop, we want the HUD to reflect the final elapsed value immediately.
        // Optionally round to the nearest second for display purposes.
        double display = roundToNearestSecond
            ? System.Math.Round(_elapsedSimSeconds, 0, System.MidpointRounding.AwayFromZero)
            : _elapsedSimSeconds;

        UpdateLabel(display);
    }


}
