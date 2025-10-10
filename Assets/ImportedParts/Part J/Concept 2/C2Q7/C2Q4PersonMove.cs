using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;

public class C2Q4PersonMove : MonoBehaviour
{
    private bool isPlaying = false;
    [SerializeField] private C2Q4PersonController personController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private C2Q4CountUpTimer countUp;

    private PlayingEventChannelSO playingEventChannel;
    private ErrorEventChannelSO errorEventChannel;

    [Header("Movement Frame (optional)")]
    [Tooltip("Assign the rotated container (whole model). If null, falls back to scene root.")]
    [SerializeField] private Transform movementFrame;

    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person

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
            Debug.LogWarning("ModelController is not assigned in C2Q4PersonMove.");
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
            if (countUp != null) countUp.timeLabel.color = Color.red;
            return;
        }

        float targetDistance = 1000f; // meters
        float targetTime = 900f;      // seconds (15 minutes)
        float add = 1000f / 900f;
        float correctSpeed = (float)Math.Round(add, 2); // 1.11 m/s

        if (countUp != null)
        {
            countUp.ConfigureAndStartUp(targetDistance, true);
        }

        isPlaying = true;
        personController.PlayWalkingAnimation(true);

        // Use the user input as speed (apply timeScale in Move call the same as before)
        StartCoroutine(Jog(targetDistance, userSpeed, correctSpeed, targetTime));
    }

    private IEnumerator Jog(float totalDistance, float userSpeed, float correctSpeed, float targetTime)
    {
        float walked = 0f;

        // Segment targets (meters scaled by constantMultiplier for world units)
        float northTarget = 250f * constantMultiplier;
        float eastTarget  = 250f * constantMultiplier;
        float southTarget = 250f * constantMultiplier;
        float westTarget  = 250f * constantMultiplier;

        // Build world-space directions from the rotated container (movement frame)
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        Vector3 northWorld = frame.TransformDirection(Vector3.forward).normalized;
        Vector3 eastWorld  = frame.TransformDirection(Vector3.right).normalized;
        Vector3 southWorld = frame.TransformDirection(Vector3.back).normalized;
        Vector3 westWorld  = frame.TransformDirection(Vector3.left).normalized;

        float[] targets = { northTarget, eastTarget, southTarget, westTarget };
        Vector3[] directions = { northWorld, eastWorld, southWorld, westWorld };

        for (int i = 0; i < targets.Length; i++)
        {
            float toWalk = Mathf.Min(totalDistance - walked, targets[i]);
            if (toWalk > 0)
            {
                personController.RotateTo(directions[i]);
                // Keep your original speed composition: userSpeed * constantMultiplier * countUp.timeScale
                float speed = userSpeed * constantMultiplier * (countUp != null ? countUp.timeScale : 1f);
                yield return StartCoroutine(personController.Move(directions[i], toWalk, speed));
                walked += toWalk;
            }
        }

        // Wait a frame to ensure timer updates after last movement
        yield return null;

        if (countUp != null)
        {
            countUp.StopTimer();
        }

        // Timer color and feedback (unchanged logic)
        if (userSpeed < 0f)
        {
            Debug.Log("Non-positive");
            modelController.errorEventChannel.RaiseEvent(4);
            if (countUp != null) countUp.timeLabel.color = Color.red;
        }
        else if (userSpeed == correctSpeed)
        {
            // Exactly 15 minutes and 1000m
            if (countUp != null)
            {
                countUp.timeLabel.color = Color.green;
                countUp.UpdateLabel(targetTime); // Force display to 15:00
            }
            Debug.Log("Perfect: Timer turns green at exactly 15 minutes and 1000m.");
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (userSpeed > 1f && userSpeed < 1.11f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(3);
            if (countUp != null) countUp.timeLabel.color = Color.red;
        }
        else if (userSpeed < correctSpeed)
        {
            // Too slow
            if (countUp != null) countUp.timeLabel.color = Color.red;
            Debug.Log("Too slow: Timer turns red and continues until 1000m is reached.");
            modelController.errorEventChannel.RaiseEvent(0);
        }
        else if (userSpeed > correctSpeed)
        {
            // Too fast
            if (countUp != null) countUp.timeLabel.color = Color.red;
            Debug.Log("Too fast: Arrived before 15 minutes, timer turns green early.");
            modelController.errorEventChannel.RaiseEvent(1);
        }

        // Stop animation
        personController.PlayWalkingAnimation(false);
        isPlaying = false;
    }
}