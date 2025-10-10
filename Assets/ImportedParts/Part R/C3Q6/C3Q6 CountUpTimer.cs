using UnityEngine;
using TMPro;

public class C3Q6CountUpTimer : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI timeLabel;
    public TextMeshProUGUI speedLabel;
    public TextMeshProUGUI accelerationLabel;

    [Header("Timer Settings")]
    [SerializeField, Min(0f)] private float timeScale = 1f;
    
    private double _elapsedSimSeconds = 0.0;
    private bool _running = false;
    private bool _isFinalized = false;
    private float _userAnswer = 0f;
    private float _accelerationLimit = 0f;
    
    public float GetTimeScale() => timeScale;
    
    public void ConfigureAndStartUp(float userVelocity, float accelerationLimit, bool startNow = true)
    {
        _userAnswer = userVelocity;
        _accelerationLimit = accelerationLimit;
        _isFinalized = false;
        ResetTimerTo(0, 0, 0);

        if (speedLabel != null)
        {
            speedLabel.text = $"v = {_userAnswer:F2} m/s";
        }

        if (accelerationLabel != null)
        {
            accelerationLabel.text = $"a = {_accelerationLimit:F2} m/s²";
        }

        if (startNow) StartTimer();
    }
    
    public void StartTimer()
    {
        _running = true;
        _isFinalized = false;
    }
    
    public void StopTimer()
    {
        _running = false;
        _isFinalized = true;
    }
    
    public void ResetTimerTo(int hours, int minutes, int seconds)
    {
        long baseSec = (long)Mathf.Max(0, hours) * 3600L
                     + (long)Mathf.Max(0, minutes) * 60L
                     + Mathf.Max(0, seconds);
        _elapsedSimSeconds = baseSec;
        UpdateLabel(_elapsedSimSeconds);
    }
    
    public void TickFixed(float dt)
    {
        if (!_running) return;
        _elapsedSimSeconds += dt * timeScale;
        UpdateLabel(_elapsedSimSeconds);
    }
    
    private void UpdateLabel(double seconds)
    {
        if (!timeLabel) return;
        
        seconds = System.Math.Max(0, seconds);
        
        int total = Mathf.FloorToInt((float)seconds);
        int h = total / 3600;
        int m = (total % 3600) / 60;
        int s = total % 60;
        float ms = (float)(seconds - total);
        
        timeLabel.text = $"{s:00}.{(ms*100):00} s";
    }
    
    public void UpdateSpeedDisplay(float speed)
    {
        if (speedLabel != null)
        {
            // Show negative velocities as well
            speedLabel.text = $"v = {speed:F2} m/s";
        }
    }
    
    public void ForceTimerValue(float value)
    {
        if (_isFinalized) return;
        _elapsedSimSeconds = value;
        UpdateLabel(_elapsedSimSeconds);
    }

    public float GetCurrentTime()
    {
        return (float)_elapsedSimSeconds;
    }

    public bool IsRunning()
    {
        return _running && !_isFinalized;
    }
}