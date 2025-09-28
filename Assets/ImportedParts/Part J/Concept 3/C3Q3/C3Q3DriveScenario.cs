using UnityEngine;
using System.Collections;

public class C3Q3DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q3PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C3Q3CountUpTimer countUp; 

    [Header("Acceleration Problem Settings")]
    [SerializeField] private float initialSpeed = 0f; // m/s (starts at rest)
    [SerializeField] private float finalSpeed = 10f;  // m/s
    [SerializeField] private float accelerationTime = 4f; // seconds

    private PlayingEventChannelSO playingEventChannel;
    private float correctAcceleration;
    private bool hasCheckedAnswer = false;

    private void Start()
    {
        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            playingEventChannel.OnEventRaised += HandlePlay;
        }
        // Calculate the correct acceleration (positive for acceleration)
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
        hasCheckedAnswer = false;
        
        // User enters acceleration as answer
        if (countUp)
        {
            countUp.ResetTimerTo(0, 0, 0);
            countUp.ConfigureAndStartUp(userAnswer, startNow: true);
        }
        
        // Start the acceleration scenario using the USER'S acceleration value
        StartCoroutine(RunScenario(userAnswer));
    }

    private IEnumerator RunScenario(float userAcceleration)
    {
        // Important: We'll use the USER'S acceleration input to demonstrate what happens
        Debug.Log($"Starting acceleration from {initialSpeed} m/s to {finalSpeed} m/s using user's acceleration: {userAcceleration} m/s²");
        
        float startTime = Time.time;
        float currentSpeed = initialSpeed;
        float elapsedTime = 0f;
        bool reachedFinalSpeed = false;
        float timeWhenReachedFinal = 0f;
        float maxTime = 10f; // Safety limit to prevent infinite loops
        
        // Start the timer for the acceleration portion
        if (countUp) countUp.StartTimer();
        
        // Set initial speed
        vehicleDriver.SetInstantSpeed(initialSpeed);
        
        // Run until we reach 10 m/s OR hit the safety time limit
        while (!reachedFinalSpeed && elapsedTime < maxTime)
        {
            elapsedTime = Time.time - startTime;
            
            // Use the USER'S acceleration value to calculate speed
            currentSpeed = initialSpeed + userAcceleration * elapsedTime;
            
            // Check if we've reached final speed
            if (currentSpeed >= finalSpeed)
            {
                reachedFinalSpeed = true;
                timeWhenReachedFinal = elapsedTime;
                Debug.Log($"Reached final speed of {finalSpeed} m/s in {timeWhenReachedFinal:F2} seconds");
                
                // Cap speed at final speed
                currentSpeed = finalSpeed;
            }
            
            // Set the instantaneous speed
            vehicleDriver.SetInstantSpeed(currentSpeed);
            
            yield return null;
        }
        
        // Stop the timer when we reach 10 m/s
        if (countUp) 
        {
            // Make sure the timer shows the exact time when we reached the final speed
            countUp.ForceTimerValue(timeWhenReachedFinal);
            countUp.StopTimer();
        }
        
        // Set final speed to exactly 10 m/s
        vehicleDriver.SetInstantSpeed(finalSpeed);
        
        // Evaluate the result
        if (reachedFinalSpeed)
        {
            if (Mathf.Approximately(timeWhenReachedFinal, accelerationTime))
            {
                // Perfect! Reached 10 m/s at exactly 4 seconds
                Debug.Log("Perfect! Reached final speed at exactly the target time.");
            }
            else if (timeWhenReachedFinal < accelerationTime)
            {
                // Too fast - reached 10 m/s before 4 seconds
                Debug.Log($"Too fast! Reached final speed at {timeWhenReachedFinal:F2}s instead of {accelerationTime}s");
            }
            else
            {
                // Too slow - reached 10 m/s after 4 seconds
                Debug.Log($"Too slow! Reached final speed at {timeWhenReachedFinal:F2}s instead of {accelerationTime}s");
            }
        }
        else
        {
            // Never reached 10 m/s (very low acceleration)
            Debug.Log($"Acceleration too low! Only reached {currentSpeed:F2} m/s by safety limit of {maxTime}s");
        }
        
        // Continue at final speed for 1 more second
        yield return new WaitForSeconds(1f);
        
        // Stop the vehicle
        vehicleDriver.SetInstantSpeed(0f);
        
        // Check the user's answer
        CheckAnswer(userAcceleration);
        
        Debug.Log("Scenario complete!");
    }
    
    private void CheckAnswer(float userAnswer)
    {
        if (hasCheckedAnswer) return;
        hasCheckedAnswer = true;
        
        // Round values for comparison
        float userRounded = Mathf.Round(userAnswer * 100f) / 100f;
        float correctRounded = Mathf.Round(correctAcceleration * 100f) / 100f;
        
        Debug.Log($"User answer: {userAnswer}, Correct: {correctAcceleration}");
        Debug.Log($"User rounded: {userRounded}, Correct rounded: {correctRounded}");
        
        if (userRounded == correctRounded)
        {
            Debug.Log("Success");
            modelController.finishedEventChannel.RaiseEvent();
            countUp.timeLabel.color = Color.green;
        }
        else if (userRounded > correctRounded && userRounded <= 3.0f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(2);
            countUp.timeLabel.color = Color.red;
        }
        else if (userRounded < correctRounded && userRounded >= 2.0f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(3);
            countUp.timeLabel.color = Color.red;
        }
        else if (userRounded > correctRounded)
        {
            Debug.Log("Greater Than");
            modelController.errorEventChannel.RaiseEvent(1);
            countUp.timeLabel.color = Color.red;
        }
        else if (userRounded < correctRounded)
        {
            Debug.Log("Less Than");
            modelController.errorEventChannel.RaiseEvent(0);
            countUp.timeLabel.color = Color.red;
        }
    }
}