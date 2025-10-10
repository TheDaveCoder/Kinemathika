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
    [SerializeField] float northTime = 120f;     // seconds (2 minutes)
    [SerializeField] float southDistance = 200f; // meters
    [SerializeField] float southTime = 60f;      // seconds (1 minute)

    [Header("Movement Frame (optional)")]
    [Tooltip("Assign the rotated container (whole model). If null, falls back to scene root.")]
    [SerializeField] private Transform movementFrame;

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
            Debug.LogWarning("ModelController is not assigned in C2Q5PersonMove.");
        }
    }

    void OnDestroy()
    {
        if (playingEventChannel != null)
            playingEventChannel.OnEventRaised -= HandlePlay;
    }

    private void HandlePlay(float userSpeed)
    {
        if (userSpeed < 0)
        {
            errorEventChannel.RaiseEvent(4);
            if (countUp != null) countUp.timeLabel.color = Color.red;
            return;
        }

        float totalDistance = northDistance + southDistance; // 600 total
        float totalTime = northTime + southTime;             // 180s total (3 mins)

        float correctSpeed = (float)Math.Round(totalDistance / totalTime, 2);
        float userRounded = (float)Math.Round(userSpeed, 2);

        // Calculate segment speeds (rounded to 2 decimals)
        float correctNorthSpeed = (float)Math.Round(northDistance / northTime, 2);
        float correctSouthSpeed = (float)Math.Round(southDistance / southTime, 2);

        if (countUp != null)
            countUp.ConfigureAndStartUp(northDistance, true); // Start with north segment

        isPlaying = true;
        personController.PlayJoggingAnimation(true);

        // Use the user input as speed
        StartCoroutine(Jog(userSpeed, correctNorthSpeed, correctSouthSpeed, correctSpeed, userRounded));
    }

    private IEnumerator Jog(float userSpeed, float correctNorthSpeed, float correctSouthSpeed, float correctSpeed, float userRounded)
    {
        // Build world directions from the rotated container
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        Vector3 northWorld = frame.TransformDirection(Vector3.forward).normalized;
        Vector3 southWorld = frame.TransformDirection(Vector3.back).normalized;

        // SEGMENT 1: NORTH
        Debug.Log($"Starting North segment: {northDistance}m in {northTime}s at speed {userSpeed}m/s");
        personController.RotateTo(northWorld);
        yield return StartCoroutine(personController.Move(northWorld, northDistance * constantMultiplier, userSpeed * constantMultiplier * (countUp != null ? countUp.timeScale : 1f)));

        // Check after north
        double elapsedAfterNorth = countUp != null ? countUp.GetElapsedSeconds() : 0.0;
        Debug.Log($"North segment complete in {elapsedAfterNorth} seconds");

        // Stop first timer, reset for south segment
        if (countUp != null)
        {
            countUp.StopTimer();
            countUp.ResetTimerTo(0, 0);
            countUp.ConfigureAndStartUp(southDistance, true);
        }

        // SEGMENT 2: SOUTH
        Debug.Log($"Starting South segment: {southDistance}m in {southTime}s at speed {userSpeed}m/s");
        personController.RotateTo(southWorld);
        yield return StartCoroutine(personController.Move(southWorld, southDistance * constantMultiplier, userSpeed * constantMultiplier * (countUp != null ? countUp.timeScale : 1f)));

        // Finalize timer
        double elapsedAfterSouth = countUp != null ? countUp.GetElapsedSeconds() : 0.0;
        if (countUp != null) countUp.StopTimer();

        // Wait a frame to ensure timer updates after last movement
        yield return null;

        // Feedback
        if (userSpeed < 0f)
        {
            Debug.Log("Non-positive");
            modelController.errorEventChannel.RaiseEvent(4);
            if (countUp != null) countUp.timeLabel.color = Color.red;
        }
        else if (userRounded == correctSpeed)
        {
            if (countUp != null) countUp.timeLabel.color = Color.green;
            Debug.Log($"Perfect: User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (userRounded > 3.33f && userRounded < 3.4f)
        {
            Debug.Log($"Close! User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(3);
            if (countUp != null) countUp.timeLabel.color = Color.red;
        }
        else if (userRounded > correctSpeed * 0.9f && userRounded < correctSpeed)
        {
            Debug.Log($"Close! User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(3);
            if (countUp != null) countUp.timeLabel.color = Color.red;
        }
        else if (userRounded < correctSpeed)
        {
            if (countUp != null) countUp.timeLabel.color = Color.red;
            Debug.Log($"Too slow: User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(0);
        }
        else if (userRounded > correctSpeed)
        {
            if (countUp != null) countUp.timeLabel.color = Color.red;
            Debug.Log($"Too fast: User entered {userRounded}, correct answer is {correctSpeed}");
            modelController.errorEventChannel.RaiseEvent(1);
        }

        personController.PlayJoggingAnimation(false);
        isPlaying = false;
    }
}