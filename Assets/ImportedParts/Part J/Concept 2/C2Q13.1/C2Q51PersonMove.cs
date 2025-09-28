using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;
public class C2Q51PersonMove : MonoBehaviour
{
    private bool isPlaying = false;
    [SerializeField] private C2Q51PersonController personController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private C2Q51CountUpTimer countUp;

    private PlayingEventChannelSO playingEventChannel;
    private ErrorEventChannelSO errorEventChannel;

    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person

    [Header("Movement Settings")]
    [SerializeField] float Distance = 200f; // meters
    [SerializeField] float Time = 180f; // seconds (3 minutes)
    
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

        // Round to 2 decimal places for consistent comparison
        float correctSpeed = (float)Math.Round(Distance / Time, 2);
        float userRounded = (float)Math.Round(userSpeed, 2);

        if (countUp != null)
        {
            countUp.ConfigureAndStartUp(Distance, true);
        }

        isPlaying = true;
        personController.PlayJoggingAnimation(true);

        // Use the user input as speed!
        StartCoroutine(Jog(userSpeed, correctSpeed, userRounded));
    }

    private IEnumerator Jog(float userSpeed, float correctSpeed, float userRounded)
    {
        // MOVEMENT NORTH ONLY
        Debug.Log($"Starting movement: {Distance}m in {Time}s at speed {userSpeed}m/s");
        personController.RotateTo(Vector3.forward);
        yield return StartCoroutine(personController.Move(Vector3.forward, Distance * constantMultiplier, userSpeed * constantMultiplier * countUp.timeScale));

        // Check final time and give feedback
        double elapsedSeconds = countUp.GetElapsedSeconds();
        countUp.StopTimer();

        // Wait a frame to ensure timer updates after movement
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
        else if (userRounded > 1.1f && userRounded < 1.15f)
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
    
        // Stop the Jog animation
        personController.PlayJoggingAnimation(false);
        isPlaying = false;
    }
}