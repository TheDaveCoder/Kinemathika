using UnityEngine;
using System.Collections;

public class C3Q2DriveScenario : MonoBehaviour 
{
    [SerializeField] private C3Q2PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C3Q2CountUpTimer countUp; 

    [Header("Acceleration Problem Settings")]
    [SerializeField] private float initialSpeed = 15f; // m/s
    [SerializeField] private float finalSpeed = 5f;    // m/s
    [SerializeField] private float decelerationTime = 2f; // seconds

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
        // Calculate the correct acceleration (negative for deceleration)
        correctAcceleration = (finalSpeed - initialSpeed) / decelerationTime;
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
        
        // User enters acceleration as answer (negative for deceleration)
        if (countUp)
        {
            countUp.ResetTimerTo(0, 0, 0);
            countUp.ConfigureAndStartUp(userAnswer, startNow: true);
        }
        
        // Start the deceleration scenario
        StartCoroutine(RunScenario(userAnswer));
    }

    private IEnumerator RunScenario(float userAnswer)
    {
        // First move with constant initial speed for a short time
        Debug.Log($"Starting with constant speed: {initialSpeed} m/s");
        vehicleDriver.SetInstantSpeed(initialSpeed);
        
        // Wait for 2 seconds at initial speed
        yield return new WaitForSeconds(2f);
        
        // Now decelerate from initialSpeed to finalSpeed in decelerationTime
        Debug.Log($"Starting deceleration from {initialSpeed} m/s to {finalSpeed} m/s in {decelerationTime} seconds");
        
        float startTime = Time.time;
        float currentSpeed = initialSpeed;
        float elapsedTime = 0f;
        
        // Start the timer for the deceleration portion
        if (countUp) countUp.StartTimer();
        
        while (elapsedTime < decelerationTime)
        {
            elapsedTime = Time.time - startTime;
            currentSpeed = initialSpeed + correctAcceleration * elapsedTime;
            
            // Clamp to ensure we don't go below final speed
            currentSpeed = Mathf.Max(currentSpeed, finalSpeed);
            
            // Set the instantaneous speed
            vehicleDriver.SetInstantSpeed(currentSpeed);
            
            yield return null;
        }
        
        // Ensure we reach exactly the final speed
        vehicleDriver.SetInstantSpeed(finalSpeed);
        
        // Stop the timer after deceleration is complete
        if (countUp) countUp.StopTimer();
        
        // Continue at final speed for a bit to show it clearly
        yield return new WaitForSeconds(2f);
        
        // Stop the vehicle
        vehicleDriver.SetInstantSpeed(0f);
        
        // Check the user's answer
        CheckAnswer(userAnswer);
        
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
        else if (userRounded > correctRounded && userRounded <= -4.5f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(2);
            countUp.timeLabel.color = Color.red;
        }
        else if (userRounded < correctRounded && userRounded >= -5.5f)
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