using UnityEngine;
using System.Collections;
using TMPro; // Add this line for TMP_Text

public class C3Q6DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q6PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C3Q6CountUpTimer countUp; 

    [Header("Velocity Problem Settings")]
    [SerializeField] private float initialSpeed = 0f; // m/s (starts at rest)
    [SerializeField] private float finalSpeed = 10f;  // m/s (correct answer)
    [SerializeField] private float acceleration = 2f; // m/s² (now editable in Inspector)
    [SerializeField] private float accelerationTime = 4f; // seconds
    [Header("Collision Settings")]
    [SerializeField] private float collisionStopDelay = 1f; // seconds to decelerate after collision
    [SerializeField] private bool useCollisionStopDelay = true; // Add this field

    private PlayingEventChannelSO playingEventChannel;
    private float correctFinalVelocity;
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
        correctFinalVelocity = finalSpeed;
        Debug.Log($"Correct final velocity: {correctFinalVelocity} m/s");
    }

    private void OnDestroy()
    {
        if (modelController && playingEventChannel != null)
        {
            playingEventChannel.OnEventRaised -= HandlePlay;
        }
    }

    private void HandlePlay(float userVelocity)
    {
        Debug.Log($"Starting scenario with user answer: {userVelocity} m/s");
        hasCheckedAnswer = false;
        hasCollided = false;
        collisionTime = 0f;

        if (countUp)
        {
            countUp.ConfigureAndStartUp(userVelocity, acceleration, true);
        }

        StartCoroutine(RunScenario(userVelocity));
    }

    private IEnumerator RunScenario(float userVelocity)
    {
        Debug.Log($"Starting acceleration from {initialSpeed} m/s to {userVelocity} m/s with acceleration {acceleration} m/s²");

        float startTime = Time.time;
        float currentSpeed = initialSpeed;
        float elapsedTime = 0f;

        if (countUp) countUp.StartTimer();

        // Determine direction (+1 for forward, -1 for reverse)
        float direction = Mathf.Sign(userVelocity - initialSpeed);
        float absAcceleration = Mathf.Abs(acceleration);

        // Run until the car reaches the user input velocity (overshoot allowed, both directions)
        while (!hasCollided && direction * (currentSpeed - userVelocity) < -0.01f)
        {
            elapsedTime = Time.time - startTime;

            currentSpeed = initialSpeed + direction * absAcceleration * elapsedTime;

            vehicleDriver.SetInstantSpeed(currentSpeed);

            if (countUp != null)
                countUp.UpdateSpeedDisplay(currentSpeed);

            yield return null;
        }

        // If collision occurred and useCollisionStopDelay is true, decelerate
        if (hasCollided && useCollisionStopDelay)
        {
            bool isDecelerating = false;
            float decelerationStartTime = 0f;
            float decelerationInitialSpeed = currentSpeed;

            while (true)
            {
                elapsedTime = Time.time - startTime;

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

                vehicleDriver.SetInstantSpeed(currentSpeed);

                if (countUp != null)
                    countUp.UpdateSpeedDisplay(currentSpeed);

                if (t >= 1f)
                {
                    currentSpeed = 0f;
                    break;
                }

                yield return null;
            }
        }

        // Clamp to userVelocity at the end if no collision, or to 0 if decelerated
        if (!hasCollided)
            currentSpeed = userVelocity;

        // Timer stops at the time it took to reach the user velocity or after deceleration
        float timerValue = hasCollided
            ? (useCollisionStopDelay ? collisionTime + collisionStopDelay : collisionTime)
            : elapsedTime;

        if (countUp)
        {
            countUp.ForceTimerValue(timerValue);
            countUp.StopTimer();
            countUp.UpdateSpeedDisplay(currentSpeed);
        }

        vehicleDriver.SetInstantSpeed(0f);

        if (countUp)
        {
            countUp.UpdateSpeedDisplay(currentSpeed);
        }

        yield return new WaitForSeconds(2f);

        CheckAnswer(userVelocity);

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

    private void CheckAnswer(float userVelocity)
    {
        if (hasCheckedAnswer) return;
        hasCheckedAnswer = true;

        float userRounded = Mathf.Round(userVelocity * 100f) / 100f;
        float correctRounded = Mathf.Round(correctFinalVelocity * 100f) / 100f;

        Debug.Log($"User answer: {userVelocity}, Correct: {correctFinalVelocity}");
        Debug.Log($"User rounded: {userRounded}, Correct rounded: {correctRounded}");

        TMP_Text velocityLabel = null;
        TMP_Text timeLabel = null;
        TMP_Text accelerationLabel = null;
        if (countUp != null)
        {
            velocityLabel = countUp.speedLabel;
            timeLabel = countUp.timeLabel;
            accelerationLabel = countUp.accelerationLabel;
        }

        Color timeColor = Color.white;
        Color speedColor = Color.white;
        Color accelColor = Color.white;

        // Use collision time delay only if enabled
        float timerValue = hasCollided
            ? (useCollisionStopDelay ? collisionTime + collisionStopDelay : collisionTime)
            : (userVelocity - initialSpeed) / acceleration;

        if (timerValue > accelerationTime + 0.01f || Mathf.Abs(userRounded - correctRounded) > 0.01f)
            timeColor = Color.red;

        float finalSimSpeed = initialSpeed + acceleration * timerValue;

        // Make velocity color red if the answer is incorrect
        if (Mathf.Abs(userRounded - correctRounded) > 0.01f)
            speedColor = Color.red;

        if (Mathf.Abs(userRounded - correctRounded) > 0.01f)
            accelColor = Color.red;

        if (timeLabel != null) timeLabel.color = timeColor;
        if (velocityLabel != null) velocityLabel.color = speedColor;
        if (accelerationLabel != null) accelerationLabel.color = accelColor;

        // Popup logic (velocity-based, as in your original)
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
            if (userRounded >= 15f && userRounded < 17.9f)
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
            if (userRounded > 18f && userRounded < 18.9f)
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

    // Ensure timer updates every frame
    private void Update()
    {
        if (countUp != null)
        {
            countUp.TickFixed(Time.deltaTime);
        }
    }
}