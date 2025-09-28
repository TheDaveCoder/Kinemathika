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

    
    // Use the user input as speed!
        StartCoroutine(Jog(targetDistance, userSpeed, correctSpeed, targetTime));
}

private IEnumerator Jog(float totalDistance, float userSpeed, float correctSpeed, float targetTime)
{
    float walked = 0f;
    float northTarget = 250f * constantMultiplier;
    float eastTarget = 250f * constantMultiplier;
    float southTarget = 250f * constantMultiplier;
    float westTarget = 250f * constantMultiplier;

    // Movement logic (same as before)
    float[] targets = { northTarget, eastTarget, southTarget, westTarget };
    Vector3[] directions = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

    for (int i = 0; i < targets.Length; i++)
    {
        float toWalk = Mathf.Min(totalDistance - walked, targets[i]);
        if (toWalk > 0)
        {
            personController.RotateTo(directions[i]);
            yield return StartCoroutine(personController.Move(directions[i], toWalk, userSpeed * constantMultiplier * countUp.timeScale));
            walked += toWalk;
        }
    }

    // Wait a frame to ensure timer updates after last movement
    yield return null;

    if (countUp != null)
        {
            countUp.StopTimer();
        }
    // Logic for timer color and feedback
        if (userSpeed < 0f)
        {
            Debug.Log("Non-positive");
            modelController.errorEventChannel.RaiseEvent(4);
            countUp.timeLabel.color = Color.red;
        }
        else if (userSpeed == correctSpeed)
        {
            // Exactly 15 minutes and 1000m
            countUp.timeLabel.color = Color.green;
            countUp.UpdateLabel(targetTime); // Force display to 15:00
            Debug.Log("Perfect: Timer turns green at exactly 15 minutes and 1000m.");
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (userSpeed > 1f && userSpeed < 1.11f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(3);
            countUp.timeLabel.color = Color.red;
        }
        else if (userSpeed < correctSpeed)
        {
            // Timer will keep counting until 1000m is reached, but it took too long
            countUp.timeLabel.color = Color.red;
            Debug.Log("Too slow: Timer turns red and continues until 1000m is reached.");
            modelController.errorEventChannel.RaiseEvent(1);

        }
        else if (userSpeed > correctSpeed)
        {
            // Arrived before 15 minutes
            countUp.timeLabel.color = Color.red;
            Debug.Log("Too fast: Arrived before 15 minutes, timer turns green early.");
            modelController.errorEventChannel.RaiseEvent(0);
        }

    
    //it will stop the Jog animation
    personController.PlayWalkingAnimation(false);
    isPlaying = false;

}

}

