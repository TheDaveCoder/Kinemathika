using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;
public class C2Q5PersonMove : MonoBehaviour
{
    private bool isPlaying = false;
    [SerializeField] private C2Q5PersonController personController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private C2Q5CountUpTimer countUp;

    private PlayingEventChannelSO playingEventChannel;
    private ErrorEventChannelSO errorEventChannel;

    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person

    [Header("Movement Settings")]
    [SerializeField] float northDistance = 400f; // meters
    [SerializeField] float northTime = 120f; // seconds (2 minutes)
    [SerializeField] float southDistance = 200f; // meters
    [SerializeField] float southTime = 60f; // seconds (1 minute)
    private void Start()
    {
        if (modelController)
        {

            playingEventChannel = modelController.playingEventChannel;
            errorEventChannel = modelController.errorEventChannel;
            playingEventChannel.OnEventRaised += HandlePlay;
        }
        else
        {
            Debug.LogWarning("ModelController is not assigned in Q5PersonMove.");
        }
    }
    void OnDestroy()
    {
        if (playingEventChannel != null)
        {
            playingEventChannel.OnEventRaised -= HandlePlay;
        }
    }
    private void HandlePlay(float userSpeed)
    {
        if (userSpeed < 0)
        {
            errorEventChannel.RaiseEvent(4);
            countUp.timeLabel.color = Color.red;
            return;
        }

        float totalDistance = northDistance + southDistance; // 600 total
        float totalTime = northTime + southTime; // 180s total (3 mins)

        // Round to 2 decimal places for consistent comparison
        float correctSpeed = (float)Math.Round(totalDistance / totalTime, 2);
        float userRounded = (float)Math.Round(userSpeed, 2);

        // Calculate segment speeds (also rounded to 2 decimal places)
        float correctNorthSpeed = (float)Math.Round(northDistance / northTime, 2);
        float correctSouthSpeed = (float)Math.Round(southDistance / southTime, 2);

        if (countUp != null)
        {
            countUp.ConfigureAndStartUp(northDistance, true); // Start with north segment
        }

        isPlaying = true;
        personController.PlayJoggingAnimation(true);

        // Use the user input as speed!
        StartCoroutine(Jog(userSpeed, correctNorthSpeed, correctSouthSpeed, correctSpeed, userRounded));
    }

    private IEnumerator Jog(float userSpeed, float correctNorthSpeed, float correctSouthSpeed, float correctSpeed, float userRounded)
    {
        // SEGMENT 1: NORTH
        Debug.Log($"Starting North segment: {northDistance}m in {northTime}s at speed {userSpeed}m/s");
        personController.RotateTo(Vector3.forward);
        yield return StartCoroutine(personController.Move(Vector3.forward, northDistance * constantMultiplier, userSpeed * constantMultiplier * countUp.timeScale));

        // Check if we've finished the north segment
        double elapsedAfterNorth = countUp.GetElapsedSeconds();
        Debug.Log($"North segment complete in {elapsedAfterNorth} seconds");

        // Stop first timer, reset for south segment
        countUp.StopTimer();
        countUp.ResetTimerTo(0, 0);
        countUp.ConfigureAndStartUp(southDistance, true);

        // SEGMENT 2: SOUTH
        Debug.Log($"Starting South segment: {southDistance}m in {southTime}s at speed {userSpeed}m/s");
        personController.RotateTo(Vector3.back);
        yield return StartCoroutine(personController.Move(Vector3.back, southDistance * constantMultiplier, userSpeed * constantMultiplier * countUp.timeScale));

        // Check final time and give feedback
        double elapsedAfterSouth = countUp.GetElapsedSeconds();
        countUp.StopTimer();

        // Wait a frame to ensure timer updates after last movement
        yield return null;

        // Logic for timer color and feedback
        if (userSpeed < 0f)
        {
            Debug.Log("Non-positive");
            modelController.errorEventChannel.RaiseEvent(4);
            countUp.timeLabel.color = Color.red;
        }
        else if (userRounded == correctSpeed)
        {
            // Exactly correct speed (comparing rounded values)
            countUp.timeLabel.color = Color.green;
            Debug.Log($"Perfect: User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (userRounded > 3.33f && userRounded  < 3.4f)
    {
        Debug.Log($"Close! User entered {userRounded}, correct answer is {correctSpeed}");
        modelController.errorEventChannel.RaiseEvent(3);
        countUp.timeLabel.color = Color.red;
    }
    else if (userRounded > correctSpeed * 0.9f && userRounded < correctSpeed)
        {
            Debug.Log($"Close! User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(3);
            countUp.timeLabel.color = Color.red;
        }
        else if (userRounded < correctSpeed)
        {
            // Timer will keep counting until distance is reached, but it took too long
            countUp.timeLabel.color = Color.red;
            Debug.Log($"Too slow: User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(1);
        }
        else if (userRounded > correctSpeed)
        {
            // Arrived before expected time
            countUp.timeLabel.color = Color.red;
            Debug.Log($"Too fast: User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(0);
        }
    
    //it will stop the Jog animation
    personController.PlayJoggingAnimation(false);
    isPlaying = false;
}

}

