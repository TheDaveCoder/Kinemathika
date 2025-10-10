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
    [SerializeField] float Time = 180f;     // seconds (3 minutes)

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
            Debug.LogWarning("ModelController is not assigned in C2Q51PersonMove.");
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

        float correctSpeed = (float)Math.Round(Distance / Time, 2);
        float userRounded = (float)Math.Round(userSpeed, 2);

        if (countUp != null)
            countUp.ConfigureAndStartUp(Distance, true);

        isPlaying = true;
        personController.PlayJoggingAnimation(true);

        StartCoroutine(Jog(userSpeed, correctSpeed, userRounded));
    }

    private IEnumerator Jog(float userSpeed, float correctSpeed, float userRounded)
    {
        // Build forward direction from the rotated container
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        Vector3 forwardWorld = frame.TransformDirection(Vector3.forward).normalized;

        // MOVEMENT (forward relative to rotated frame)
        Debug.Log($"Starting movement: {Distance}m in {Time}s at speed {userSpeed}m/s");
        personController.RotateTo(forwardWorld);
        yield return StartCoroutine(personController.Move(forwardWorld, Distance * constantMultiplier, userSpeed * constantMultiplier * (countUp != null ? countUp.timeScale : 1f)));

        // Finalize timer
        double elapsedSeconds = countUp != null ? countUp.GetElapsedSeconds() : 0.0;
        if (countUp != null) countUp.StopTimer();

        // Wait a frame to ensure timer updates after movement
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
        else if (userRounded > 1.1f && userRounded < 1.15f)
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