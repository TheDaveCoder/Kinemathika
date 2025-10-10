using UnityEngine;
using System.Collections;
using TMPro; // Add this line for TMP_Text

public class C3Q13DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q13PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C3Q13CountUpTimer countUp; 

    [Header("Acceleration Problem Settings")]
    [SerializeField] private float initialSpeed = 0f; // m/s (starts at rest)
    [SerializeField] private float finalSpeed = 10f;  // m/s
    [SerializeField] private float accelerationTime = 4f; // seconds
    [SerializeField] private float collisionStopDelay = 1f; // seconds to decelerate after collision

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
            playingEventChannel.OnEventRaised += HandlePlay;
        }
        correctAcceleration = (finalSpeed - initialSpeed) / accelerationTime;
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
        Debug.Log($"Starting scenario with user answer: {userAnswer} m/s²");
        hasCheckedAnswer = false;
        hasCollided = false;
        collisionTime = 0f;

        if (countUp)
        {
            countUp.ResetTimerTo(0, 0, 0);
            countUp.ConfigureAndStartUp(userAnswer, startNow: true);
        }

        StartCoroutine(RunScenario(userAnswer));
    }

    private IEnumerator RunScenario(float userAcceleration)
    {
        Debug.Log($"Starting acceleration from {initialSpeed} m/s to {finalSpeed} m/s in {accelerationTime} seconds");

        float startTime = Time.time;
        float currentSpeed = initialSpeed;
        float elapsedTime = 0f;

        if (countUp) countUp.StartTimer();

        bool isDecelerating = false;
        float decelerationStartTime = 0f;
        float decelerationInitialSpeed = 0f;

        while (elapsedTime < accelerationTime)
        {
            elapsedTime = Time.time - startTime;

            if (!hasCollided)
            {
                currentSpeed = initialSpeed + userAcceleration * elapsedTime;
            }
            else
            {
                if (!isDecelerating)
                {
                    isDecelerating = true;
                    decelerationStartTime = elapsedTime;
                    decelerationInitialSpeed = currentSpeed;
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

            vehicleDriver.SetInstantSpeed(currentSpeed);

            if (countUp != null)
                countUp.UpdateSpeedDisplay(currentSpeed);

            yield return null;
        }

        // Timer stops at collision time + delay or at accelerationTime if no collision
        float timerValue = hasCollided ? collisionTime + collisionStopDelay : accelerationTime;
        float finalSimSpeed = hasCollided ? 0f : initialSpeed + userAcceleration * accelerationTime;

        if (countUp)
        {
            countUp.ForceTimerValue(timerValue);
            countUp.StopTimer();
            countUp.UpdateSpeedDisplay(finalSimSpeed); // Shows the final velocity
        }

        // Force stop the car at the end of the simulation (regardless of collision)
        vehicleDriver.SetInstantSpeed(0f);

        // After stopping the car, update the HUD again to ensure it shows the finalSimSpeed
        if (countUp)
        {
            countUp.UpdateSpeedDisplay(finalSimSpeed);
        }

        yield return new WaitForSeconds(2f);

        CheckAnswer(userAcceleration);

        Debug.Log("Scenario complete!");
    }

    // This function will be called when a collision occurs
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

        // Reference to HUD labels (assumes you have public TMP_Text fields in C3Q1CountUpTimer)
        TMP_Text accelerationLabel = null;
        TMP_Text timeLabel = null;
        TMP_Text speedLabel = null;
        if (countUp != null)
        {
            accelerationLabel = countUp.accelerationLabel;
            timeLabel = countUp.timeLabel;
            speedLabel = countUp.speedLabel;
        }

        // Default all to white
        Color timeColor = Color.white;
        Color speedColor = Color.white;
        Color accelColor = Color.white;

        // Time check: if timerValue > accelerationTime, turn red
        float timerValue = hasCollided ? collisionTime + collisionStopDelay : accelerationTime;
        if (timerValue > accelerationTime + 0.01f) // small tolerance
            timeColor = Color.red;

        // Speed check: final speed at end of simulation
        float finalSimSpeed = initialSpeed + userAnswer * accelerationTime;
        if (Mathf.Abs(finalSimSpeed - finalSpeed) > 0.01f)
            speedColor = Color.red;

        // Acceleration check: if not correct, turn red
        if (Mathf.Abs(userRounded - correctRounded) > 0.01f)
            accelColor = Color.red;

        // Set HUD colors
        if (timeLabel != null) timeLabel.color = timeColor;
        if (speedLabel != null) speedLabel.color = speedColor;
        if (accelerationLabel != null) accelerationLabel.color = accelColor;

        // Popup logic (unchanged)
        if (userRounded < 0f)
        {
            modelController.errorEventChannel.RaiseEvent(0);
        }
        else if (userRounded == correctRounded)
        {
            Debug.Log("Success");
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (userRounded < correctRounded)
        {
            if (userRounded >= 5f && userRounded < 8f)
            {   
                //Less Than but close
                modelController.errorEventChannel.RaiseEvent(2);
            }
            else
            {   
                //Less Than
                modelController.errorEventChannel.RaiseEvent(1);
            }
        }
        else if (userRounded > correctRounded)
        {
            if (userRounded > 8f && userRounded < 9.1f)
            {
                //Greater Than but close
                modelController.errorEventChannel.RaiseEvent(3);
            }
            else
            {
                //Greater Than
                modelController.errorEventChannel.RaiseEvent(4);
            }
        }
    }
}