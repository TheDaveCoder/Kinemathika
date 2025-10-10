using UnityEngine;
using System.Collections;

public class C3Q3DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q3PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C3Q3CountUpTimer countUp; 

    [Header("Acceleration Problem Settings")]
    [SerializeField] private float initialSpeed = 0f;           // m/s (starts at rest)
    [SerializeField] private float finalSpeed = 10f;            // m/s (target if user is correct)
    [SerializeField] private float accelerationTime = 4f;       // seconds
    [SerializeField] private float collisionStopDelay = 1f;     // seconds to decelerate after collision
    [SerializeField] private float negativeInputDistance = 2f;  // meters to move for negative input

    private PlayingEventChannelSO playingEventChannel;
    private float correctAcceleration;
    private bool hasCheckedAnswer = false;
    private bool hasCollided = false;
    private float collisionTime = 0f;

    private void Start()
    {
        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            if (playingEventChannel != null)
                playingEventChannel.OnEventRaised += HandlePlay;
        }

        // a = (vf - vi) / t
        correctAcceleration = (finalSpeed - initialSpeed) / Mathf.Max(0.0001f, accelerationTime);
        Debug.Log($"Correct acceleration: {correctAcceleration} m/s²");
    }

    private void OnDestroy()
    {
        if (modelController && playingEventChannel != null)
        {
            playingEventChannel.OnEventRaised -= HandlePlay;
        }
    }

    private void HandlePlay(float userAnswer)
    {
        hasCheckedAnswer = false;
        hasCollided = false;
        collisionTime = 0f;

        if (countUp)
        {
            countUp.ResetTimerTo(0, 0, 0);
            countUp.ConfigureAndStartUp(userAnswer, startNow: true);
        }

        // Handle negative input directly here (backward nudge), do not run the scenario
        if (userAnswer < 0f)
        {
            // Backward movement preview
            vehicleDriver.MoveInstantSpeed(-2f, negativeInputDistance);

            // Grade immediately (event 4) and color UI
            modelController?.errorEventChannel.RaiseEvent(4);
            if (countUp)
            {
                countUp.timeLabel.color = Color.red;
                countUp.speedLabel.color = Color.red;
                countUp.accelerationLabel.color = Color.red;
            }

            return;
        }

        // Positive inputs -> run the acceleration scenario
        StartCoroutine(RunScenario(userAnswer));
    }

    private IEnumerator RunScenario(float userAcceleration)
    {
        Debug.Log($"Starting acceleration from {initialSpeed} m/s to {finalSpeed} m/s in {accelerationTime} seconds");

        float startTime = Time.time;
        float currentSpeed = initialSpeed;
        float elapsedTime = 0f;

        // Start timekeeping
        if (countUp) countUp.StartTimer();

        bool isDecelerating = false;
        float decelerationStartTime = 0f;
        float decelerationInitialSpeed = 0f; // speed at the instant of collision (used for final display if collision occurs)

        while (elapsedTime < accelerationTime)
        {
            elapsedTime = Time.time - startTime;

            if (!hasCollided)
            {
                // v(t) = vi + a*t
                currentSpeed = initialSpeed + userAcceleration * elapsedTime;
            }
            else
            {
                // Collision path: start decelerating to 0 over collisionStopDelay
                if (!isDecelerating)
                {
                    isDecelerating = true;
                    decelerationStartTime = elapsedTime;
                    decelerationInitialSpeed = currentSpeed; // freeze speed at collision moment for final display
                    collisionTime = elapsedTime;
                }

                float decelElapsed = elapsedTime - decelerationStartTime;
                float t = Mathf.Clamp01(decelElapsed / collisionStopDelay);
                currentSpeed = Mathf.Lerp(decelerationInitialSpeed, 0f, t);

                if (t >= 1f)
                {
                    currentSpeed = 0f;
                    break;
                }
            }

            // Apply to vehicle and UI each frame
            vehicleDriver.SetInstantSpeed(currentSpeed);
            if (countUp != null)
                countUp.UpdateSpeedDisplay(currentSpeed);

            yield return null;
        }

        // Compute final values for UI
        float timerValue = hasCollided ? collisionTime + collisionStopDelay : accelerationTime;

        // Final velocity we want to DISPLAY on the UI after the run:
        // - If collision occurred: show the speed at the instant of collision.
        // - Otherwise: show the analytic final speed after the full acceleration duration.
        float finalDisplaySpeed = hasCollided
            ? Mathf.Max(0f, decelerationInitialSpeed)
            : initialSpeed + userAcceleration * accelerationTime;

        // Finalize timer
        if (countUp)
        {
            countUp.ForceTimerValue(timerValue);
            countUp.StopTimer();
        }

        // Stop physics, then overwrite the UI with the final velocity (prevents 0.00 from lingering)
        vehicleDriver.SetInstantSpeed(0f);
        if (countUp != null)
            countUp.UpdateSpeedDisplay(finalDisplaySpeed);

        // Small pause before grading
        yield return new WaitForSeconds(2f);

        CheckAnswer(userAcceleration);

        Debug.Log("Scenario complete!");
    }

    // Collision detection flips the scenario into the decelerating branch
    private void OnCollisionEnter(Collision collision)
    {
        if (!hasCollided)
        {
            hasCollided = true;
            Debug.Log($"Car collided with: {collision.gameObject.name}, starting deceleration.");
        }
    }

    private void CheckAnswer(float userAnswer)
    {
        if (hasCheckedAnswer) return;
        hasCheckedAnswer = true;

        float userRounded = Mathf.Round(userAnswer * 100f) / 100f;
        float correctRounded = Mathf.Round(correctAcceleration * 100f) / 100f;

        Debug.Log($"User answer: {userAnswer}, Correct: {correctAcceleration}");
        Debug.Log($"User rounded: {userRounded}, Correct rounded: {correctRounded}");

        // Negative input already handled in HandlePlay, but guard here too
        if (userAnswer < 0f)
        {
            modelController?.errorEventChannel.RaiseEvent(4);
            if (countUp)
            {
                countUp.timeLabel.color = Color.red;
                countUp.speedLabel.color = Color.red;
                countUp.accelerationLabel.color = Color.red;
            }
            return;
        }

        if (userRounded == correctRounded)
        {
            Debug.Log("Success");
            modelController?.finishedEventChannel.RaiseEvent();
            if (countUp)
            {
                countUp.timeLabel.color = Color.green;
                countUp.speedLabel.color = Color.green;
                countUp.accelerationLabel.color = Color.green;
            }
        }
        // Close high (2.50 < a <= 3.00) -> Event 2
        else if (userRounded > 2.5f && userAnswer <= 3f)
        {
            Debug.Log("Close high (a slightly too large).");
            modelController?.errorEventChannel.RaiseEvent(2);
            if (countUp)
            {
                countUp.timeLabel.color = Color.red;
                countUp.speedLabel.color = Color.red;
                countUp.accelerationLabel.color = Color.red;
            }
        }
        // Greater than correct (too large) -> Event 1
        else if (userRounded > correctRounded)
        {
            Debug.Log("Too large.");
            modelController?.errorEventChannel.RaiseEvent(1);
            if (countUp)
            {
                countUp.timeLabel.color = Color.red;
                countUp.speedLabel.color = Color.red;
                countUp.accelerationLabel.color = Color.red;
            }
        }
        // Close low (2.00 < a < 2.50) -> Event 3
        else if (userRounded > 2f && userAnswer < 2.5f)
        {
            Debug.Log("Close low (a slightly too small).");
            modelController?.errorEventChannel.RaiseEvent(3);
            if (countUp)
            {
                countUp.timeLabel.color = Color.red;
                countUp.speedLabel.color = Color.red;
                countUp.accelerationLabel.color = Color.red;
            }
        }
        // Less than correct -> Event 0
        else if (userRounded < correctRounded)
        {
            Debug.Log("Too small.");
            modelController?.errorEventChannel.RaiseEvent(0);
            if (countUp)
            {
                countUp.timeLabel.color = Color.red;
                countUp.speedLabel.color = Color.red;
                countUp.accelerationLabel.color = Color.red;
            }
        }
    }
}