using UnityEngine;
using System.Collections;
using TMPro;

public class C3Q6DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q6PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C3Q6CountUpTimer countUp; 

    [Header("Velocity Problem Settings")]
    [SerializeField] private float initialSpeed = 0f; // m/s (starts at rest)
    [SerializeField] private float acceleration = 3f; // m/s²
    [SerializeField] private float accelerationTime = 6f; // seconds
    [SerializeField] private float collisionStopDelay = 1f; // seconds to decelerate after collision

    [Header("Collision Settings")]
    [SerializeField] private bool enableCollisionDeceleration = true;
    [SerializeField] private float fallThreshold = -5f;

    [Header("Force Stop Settings")]
    [SerializeField] private bool forceStopOnVelocity = false;

    [Header("Inspector Override")]
    [SerializeField] private float inspectorFinalVelocity = 0f;
    [SerializeField] private bool useInspectorFinalVelocity = false;

    private PlayingEventChannelSO playingEventChannel;
    private float correctFinalVelocity;
    private bool hasCheckedAnswer = false;
    private bool hasCollided = false;
    private float collisionTime = 0f;
    private float startTime = 0f;

    // New: remember the user's submitted velocity so we can evaluate on fall
    private float currentUserFinalVelocity = 0f;

    private void Start()
    {
        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            playingEventChannel.OnEventRaised += HandlePlay;
        }
        if (useInspectorFinalVelocity)
        {
            correctFinalVelocity = inspectorFinalVelocity;
        }
        else
        {
            correctFinalVelocity = initialSpeed + acceleration * accelerationTime;
        }
        Debug.Log($"Correct final velocity: {correctFinalVelocity} m/s");
    }

    private void OnDestroy()
    {
        if (modelController && playingEventChannel != null)
        {
            playingEventChannel.OnEventRaised -= HandlePlay;
        }
    }

    private void Update()
    {
        // Update timer every frame
        if (countUp != null)
        {
            countUp.TickFixed(Time.deltaTime);
        }

        // Check if car has fallen below threshold
        if (!hasCollided && transform.position.y < fallThreshold)
        {
            hasCollided = true;
            collisionTime = Time.time - startTime;

            // Capture the current speed before freezing display
            float finalSpeed = vehicleDriver != null ? vehicleDriver.GetCurrentSpeed() : 0f;

            // Only stop the HUD timer and update the HUD, do NOT stop or freeze the car
            if (countUp)
            {
                countUp.ForceTimerValue(collisionTime);
                countUp.UpdateSpeedDisplay(finalSpeed);
                countUp.StopTimer();
            }

            Debug.Log($"Car fell off platform at time: {collisionTime:F2}s with speed: {finalSpeed:F2} m/s");

            // New: evaluate the answer now that the HUD has stopped
            // Guarded by hasCheckedAnswer inside CheckAnswer to avoid duplicate calls
            CheckAnswer(currentUserFinalVelocity, collisionTime);
        }
    }

    private void HandlePlay(float userFinalVelocity)
    {
        Debug.Log($"Starting scenario with user final velocity: {userFinalVelocity} m/s");
        hasCheckedAnswer = false;
        hasCollided = false;
        collisionTime = 0f;

        // Store user's input so Update() can call CheckAnswer on fall
        currentUserFinalVelocity = userFinalVelocity;

        if (countUp)
        {
            countUp.ResetTimerTo(0, 0, 0);
            countUp.ConfigureAndStartUp(userFinalVelocity, acceleration, startNow: true);
        }

        StartCoroutine(RunScenario(userFinalVelocity));
    }

    private IEnumerator RunScenario(float userFinalVelocity)
    {
        Debug.Log($"Simulating acceleration at {acceleration} m/s² until reaching user velocity.");

        startTime = Time.time;
        float currentSpeed = initialSpeed;
        float elapsedTime = 0f;
        bool reachedUserVelocity = false;

        if (countUp) countUp.StartTimer();

        bool isDecelerating = false;
        float decelerationStartTime = 0f;
        float decelerationInitialSpeed = 0f;

        // Check for negative velocity
        bool isNegativeVelocity = userFinalVelocity < 0f;
        float targetVelocity = Mathf.Abs(userFinalVelocity);

        // Calculate the exact time to reach the target velocity
        float exactTime = (targetVelocity - initialSpeed) / acceleration;
        exactTime = Mathf.Max(0f, exactTime);

        while (!reachedUserVelocity && !hasCollided)
        {
            elapsedTime = Time.time - startTime;

            if (!hasCollided)
            {
                currentSpeed = initialSpeed + acceleration * elapsedTime;

                // Forced stop logic: use exact time and value
                if (forceStopOnVelocity && elapsedTime >= exactTime)
                {
                    float directedSpeed = isNegativeVelocity ? -targetVelocity : targetVelocity;
                    vehicleDriver.SetInstantSpeed(directedSpeed);

                    if (countUp)
                    {
                        countUp.ForceTimerValue(exactTime);
                        countUp.StopTimer();
                        countUp.UpdateSpeedDisplay(directedSpeed);
                    }

                    vehicleDriver.SetInstantSpeed(0f); // FULL STOP

                    CheckAnswer(userFinalVelocity, exactTime);

                    yield break;
                }

                // Normal update
                float directedSpeedLoop = isNegativeVelocity ? -currentSpeed : currentSpeed;
                vehicleDriver.SetInstantSpeed(directedSpeedLoop);

                if (countUp != null)
                {
                    countUp.UpdateSpeedDisplay(directedSpeedLoop);
                }
            }
            else
            {
                // --- Collision deceleration logic remains unchanged ---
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

                vehicleDriver.SetInstantSpeed(currentSpeed);
            }

            yield return null;
        }

        if (countUp && !forceStopOnVelocity)
        {
            countUp.ForceTimerValue(elapsedTime);
            countUp.StopTimer();
            countUp.UpdateSpeedDisplay(userFinalVelocity);
        }

        vehicleDriver.SetInstantSpeed(0f); // FULL STOP after scenario

        yield return new WaitForSeconds(2f);

        if (!forceStopOnVelocity)
        {
            CheckAnswer(userFinalVelocity, elapsedTime);
            Debug.Log("Scenario complete!");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!hasCollided && enableCollisionDeceleration)
        {
            hasCollided = true;
            Debug.Log($"Car collided with: {collision.gameObject.name}, starting deceleration.");
        }
    }

    private void CheckAnswer(float userFinalVelocity, float timerValue)
    {
        if (hasCheckedAnswer) return;
        hasCheckedAnswer = true;

        float userRounded = Mathf.Round(userFinalVelocity * 100f) / 100f;
        float correctRounded = Mathf.Round(correctFinalVelocity * 100f) / 100f;

        Debug.Log($"User answer: {userFinalVelocity}, Correct: {correctFinalVelocity}");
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

        Color timeColor = Color.green;
        Color velocityColor = Color.green;
        Color accelColor = Color.green;

        if (userRounded > correctRounded + 0.01f)
        {
            timeColor = Color.red;
            velocityColor = Color.red;
            accelColor = Color.red;
            
            if (countUp != null)
            {
                countUp.UpdateSpeedDisplay(userFinalVelocity);
            }
        }
        else if (userRounded < correctRounded - 0.01f)
        {
            timeColor = Color.red;
            velocityColor = Color.red;
            accelColor = Color.red;
            
            if (countUp != null)
            {
                countUp.UpdateSpeedDisplay(userFinalVelocity);
            }
        }

        if (timeLabel != null) timeLabel.color = timeColor;
        if (velocityLabel != null) velocityLabel.color = velocityColor;
        if (accelerationLabel != null) accelerationLabel.color = accelColor;

        // Error Events:
        // 0 = Negative velocity input
        // 1 = less than correct velocity (< 15 m/s)
        // 2 = Close but less than correct velocity (15-18 m/s)
        // 3 = Close but greater than correct velocity (18-23 m/s)
        // 4 = greater than correct velocity (> 23 m/s)

        if (userRounded < 0f)
        {
            // Error 0: Negative velocity input
            modelController.errorEventChannel.RaiseEvent(0);
        }
        else if (userRounded == correctRounded)
        {
            // Correct answer: Exactly 18 m/s
            Debug.Log("Success");
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (userRounded < correctRounded)
        {
            if (userRounded >= 16f && userRounded < 18f)
            {   
                // Error 2: Close but less than correct velocity
                // Range: [15, 18) m/s
                modelController.errorEventChannel.RaiseEvent(2);
            }
            else
            {   
                // Error 1: Much less than correct velocity
                // Range: < 15 m/s
                modelController.errorEventChannel.RaiseEvent(1);
            }
        }
        else if (userRounded > correctRounded)
        {
            if (userRounded > 18f && userRounded < 19f)
            {
                // Error 3: Close but greater than correct velocity
                // Range: (18, 23) m/s
                modelController.errorEventChannel.RaiseEvent(3);
            }
            else
            {
                // Error 4: Much greater than correct velocity
                // Range: >= 21 m/s
                modelController.errorEventChannel.RaiseEvent(4);
            }
        }
    }
}
