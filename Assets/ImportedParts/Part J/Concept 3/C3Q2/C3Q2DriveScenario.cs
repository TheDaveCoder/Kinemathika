using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class C3Q2DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q2PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private C3Q2CountUpTimer countUp;
    [SerializeField] private ModelController modelController;

    [Header("Speed Settings - Physics Problem: 15 m/s to 5 m/s in 2 seconds")]
    [SerializeField] private float maximumSpeed = 15f;     // v0 at start of decel (15 m/s)
    [SerializeField] private float initialSpeed = 0f;      // speed before accelerating to max
    [SerializeField] private float finalSpeed = 5f;        // target vf after decel (5 m/s)
    [SerializeField] private float decelerationTime = 2f;  // decel duration (2 s)

    [Header("Timing Settings (kept short)")]
    [SerializeField] private float accelerationTime = 1f;      // quick accel to max
    [SerializeField] private float maxSpeedHoldTime = 0.5f;    // brief hold at max
    [SerializeField] private float decelerationTransition = 1f; // required 1 s transition

    [Header("Optional UI References")]
    [SerializeField] private TMP_Text speedDisplay;
    [SerializeField] private TMP_Text statusDisplay;

    [Header("Events")]
    public UnityEvent onDecelerationStarted; // fired exactly when deceleration begins

    private PlayingEventChannelSO playingEventChannel;
    private bool isSimulating = false;
    private float userDecelerationInput = 0f; // user’s a (expected -5)
    private float correctDeceleration = -5f;

    private void Start()
    {
        if (modelController != null)
        {
            playingEventChannel = modelController.playingEventChannel;
            if (playingEventChannel != null)
                playingEventChannel.OnEventRaised += HandleUserInput;
        }

        correctDeceleration = (finalSpeed - maximumSpeed) / Mathf.Max(0.0001f, decelerationTime);
        UpdateStatusDisplay($"Ready! Problem: {maximumSpeed} → {finalSpeed} m/s in {decelerationTime}s (a = {correctDeceleration:F2} m/s²)");
    }

    private void OnDestroy()
    {
        if (playingEventChannel != null)
            playingEventChannel.OnEventRaised -= HandleUserInput;
    }

    // Called when the user clicks the Answer button (passes their deceleration)
    private void HandleUserInput(float userDeceleration)
    {
        if (isSimulating) return;

        userDecelerationInput = userDeceleration; // e.g., -5
        StartCoroutine(RunDrivingSimulation());
    }

    private void UpdateStatusDisplay(string message)
    {
        if (statusDisplay != null) statusDisplay.text = message;
        Debug.Log(message);
    }

    private void UpdateSpeedDisplay(float speed)
    {
        if (speedDisplay != null) speedDisplay.text = $"{speed:F1} m/s";
    }

    private IEnumerator RunDrivingSimulation()
    {
        isSimulating = true;
        UpdateStatusDisplay("Accelerating to maximum speed...");

        // Phase 1: accelerate to maximumSpeed
        yield return StartCoroutine(AccelerateToMaxSpeed());

        // Phase 2: hold at maximumSpeed briefly
        yield return StartCoroutine(HoldAtMaxSpeed());

        // Phase 3: 1-second transition before decel (timer NOT running)
        yield return StartCoroutine(TransitionToDeceleration());

        // Phase 4: apply user deceleration (timer starts here)
        yield return StartCoroutine(ApplyUserDeceleration());

        // Result/check
        CompleteSimulation();
        isSimulating = false;
    }

    private IEnumerator AccelerateToMaxSpeed()
    {
        float startTime = Time.time;
        float elapsed = 0f;

        while (elapsed < accelerationTime)
        {
            elapsed = Time.time - startTime;
            float t = Mathf.Clamp01(elapsed / accelerationTime);
            float currentSpeed = Mathf.Lerp(initialSpeed, maximumSpeed, t);
            vehicleDriver.SetInstantSpeed(currentSpeed);
            UpdateSpeedDisplay(currentSpeed);
            yield return null;
        }

        vehicleDriver.SetInstantSpeed(maximumSpeed);
        UpdateSpeedDisplay(maximumSpeed);
        UpdateStatusDisplay($"Reached {maximumSpeed} m/s");
    }

    private IEnumerator HoldAtMaxSpeed()
    {
        float startTime = Time.time;
        while (Time.time - startTime < maxSpeedHoldTime)
        {
            vehicleDriver.SetInstantSpeed(maximumSpeed);
            UpdateSpeedDisplay(maximumSpeed);
            yield return null;
        }
        UpdateStatusDisplay("Holding complete");
    }

    private IEnumerator TransitionToDeceleration()
    {
        UpdateStatusDisplay("Transitioning to deceleration...");
        float startTime = Time.time;
        float elapsed = 0f;

        while (elapsed < decelerationTransition)
        {
            elapsed = Time.time - startTime;
            // Keep max speed during transition; timer not running yet
            vehicleDriver.SetInstantSpeed(maximumSpeed);
            UpdateSpeedDisplay(maximumSpeed);
            yield return null;
        }
        UpdateStatusDisplay("Deceleration starting...");
    }

    private IEnumerator ApplyUserDeceleration()
    {
        // Fire event the instant deceleration begins (e.g., trigger pedestrian to walk 20m)
        onDecelerationStarted?.Invoke();

        // Timer starts ONLY when deceleration begins
        if (countUp != null)
        {
            countUp.ConfigureAndStartUp(userDecelerationInput, startNow: true);
        }

        float startTime = Time.time;
        float elapsed = 0f;

        while (elapsed < decelerationTime)
        {
            elapsed = Time.time - startTime;

            // Clamp elapsed used for kinematics so the last frame uses exact decelerationTime
            float t = Mathf.Min(elapsed, decelerationTime);

            // v(t) = v0 + a*t
            float currentSpeed = maximumSpeed + (userDecelerationInput * t);

            vehicleDriver.SetInstantSpeed(currentSpeed);
            UpdateSpeedDisplay(currentSpeed);

            yield return null;
        }

        // End exactly at the analytically correct final speed for the user's input over decelerationTime
        float actualFinalSpeed = maximumSpeed + (userDecelerationInput * decelerationTime);
        vehicleDriver.SetInstantSpeed(actualFinalSpeed);
        UpdateSpeedDisplay(actualFinalSpeed);

        // Force the timer label to exactly decelerationTime (e.g., 2.00s)
        if (countUp != null)
        {
            countUp.ForceTimerValue(decelerationTime);
            countUp.StopTimer();
        }

        Debug.Log($"Decel done. a={userDecelerationInput:F2} m/s², vf(user)={actualFinalSpeed:F2} m/s");
    }

    private void CompleteSimulation()
    {
        float a = userDecelerationInput;     // user's answer (expected -5)
        float correct = correctDeceleration; // -5 for 15 -> 5 in 2s

        // Compare at 2 decimals
        float aRounded = Mathf.Round(a * 100f) / 100f;
        float correctRounded = Mathf.Round(correct * 100f) / 100f;

        if (Mathf.Approximately(aRounded, correctRounded))
        {
            UpdateStatusDisplay("Correct! ✅");
            modelController?.finishedEventChannel.RaiseEvent();
            SetLabelColors(Color.green);
            return;
        }

        // Error conditions (retain your format; corrected values/signs):
        // Close (too negative): between -6 and -5  -> Event 3
        if (a > -6f && a < -5f)
        {
            UpdateStatusDisplay("Close (too negative).");
            modelController?.errorEventChannel.RaiseEvent(3);
            SetLabelColors(Color.red);
        }
        // Close (not negative enough): between -5 and -4 -> Event 2
        else if (a > -5f && a < -4f)
        {
            UpdateStatusDisplay("Close (not negative enough).");
            modelController?.errorEventChannel.RaiseEvent(2);
            SetLabelColors(Color.red);
        }
        // Much more negative (<= -6), e.g., -7 -> Event 0
        else if (a <= -6f)
        {
            UpdateStatusDisplay("Too negative.");
            modelController?.errorEventChannel.RaiseEvent(0);
            SetLabelColors(Color.red);
        }
        // Greater (toward zero or positive): >= -4, e.g., -3 -> Event 1
        else
        {
            UpdateStatusDisplay("Too small in magnitude.");
            modelController?.errorEventChannel.RaiseEvent(1);
            SetLabelColors(Color.red);
        }
    }
    

    // Color helpers so speed/acceleration labels also change color
    private void SetLabelColors(Color c)
    {
        if (countUp == null) return;
        ForceLabelColor(countUp.timeLabel, c);
        ForceLabelColor(countUp.speedLabel, c);
        ForceLabelColor(countUp.accelerationLabel, c);
    }

    private static void ForceLabelColor(TMP_Text txt, Color c)
    {
        if (!txt) return;
        txt.enableVertexGradient = false;
        txt.colorGradientPreset = null;
        txt.overrideColorTags = true;
        txt.color = c;
    }

    public void SetSimulationParameters(float maxSpeed, float initSpeed, float finSpeed, float decelTime)
    {
        maximumSpeed = Mathf.Max(0f, maxSpeed);
        initialSpeed = Mathf.Max(0f, initSpeed);
        finalSpeed = Mathf.Clamp(finSpeed, 0f, maximumSpeed);
        decelerationTime = Mathf.Max(0.1f, decelTime);
        correctDeceleration = (finalSpeed - maximumSpeed) / decelerationTime;
    }

    private void OnValidate()
    {
        maximumSpeed = Mathf.Max(0f, maximumSpeed);
        initialSpeed = Mathf.Max(0f, initialSpeed);
        finalSpeed = Mathf.Clamp(finalSpeed, 0f, maximumSpeed);
        decelerationTime = Mathf.Max(0.1f, decelerationTime);
        accelerationTime = Mathf.Max(0.05f, accelerationTime);
        maxSpeedHoldTime = Mathf.Max(0f, maxSpeedHoldTime);
        decelerationTransition = Mathf.Max(0f, decelerationTransition);

        correctDeceleration = (finalSpeed - maximumSpeed) / decelerationTime;
    }
}