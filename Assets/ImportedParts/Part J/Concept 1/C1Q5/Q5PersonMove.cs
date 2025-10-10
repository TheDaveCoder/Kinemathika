using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Q5PersonMove : MonoBehaviour
{
    private bool isPlaying = false;
    [SerializeField] private Q5PersonController personController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private Q5DistanceTracker distanceTracker;

    private PlayingEventChannelSO playingEventChannel;
    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private List<GameObject> popups = new List<GameObject>();

    [Header("Input limits")]
    [SerializeField] private float maxInputDistance = 400f; // Maximum allowed input distance

    [Header("Movement Frame (optional)")]
    [Tooltip("Assign the rotated container (whole model). If null, falls back to scene root.")]
    [SerializeField] private Transform movementFrame;

    private float constantMultiplier = 0.3f; // tuning multiplier

    private void Start()
    {
        // Scale with parent uniformly if present (like Q1)
        constantMultiplier *= transform.parent != null ? transform.parent.localScale.x : 1f;

        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            errorEventChannel   = modelController.errorEventChannel;
            if (playingEventChannel != null)
                playingEventChannel.OnEventRaised += HandlePlay;
        }
        else
        {
            Debug.LogWarning("ModelController is not assigned in Q5PersonMove.");
        }
    }

    private void OnDestroy()
    {
        if (playingEventChannel != null)
            playingEventChannel.OnEventRaised -= HandlePlay;
    }

    private void HandlePlay(float totalDistance)
    {
        if (totalDistance > maxInputDistance)
        {
            Debug.Log($"Input distance {totalDistance}m exceeds maximum of {maxInputDistance}m. Capping at maximum.");
            totalDistance = maxInputDistance;
        }

        if (totalDistance < 0 && distanceTracker != null)
        {
            distanceTracker.SetDisplay(totalDistance);
        }

        isPlaying = true;
        personController.PlayJoggingAnimation(true);
        Debug.Log($"User entered total distance: {totalDistance} meters");

        // Base speed (includes timeScale once)
        float speed = 3f * constantMultiplier * (distanceTracker != null ? distanceTracker.timeScale : 1f);

        StartCoroutine(Jog(totalDistance * constantMultiplier, speed, totalDistance));
    }

    private IEnumerator Jog(float totalDistance, float speed, float rawUserInput)
    {
        float northTarget      = 200f * constantMultiplier;
        float southTarget      = 50f  * constantMultiplier;
        float correctDistance  = 250f * constantMultiplier;

        // Use the rotated container (movement frame) to compute world directions
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        Vector3 northWorld = frame.TransformDirection(Vector3.forward).normalized;
        Vector3 southWorld = frame.TransformDirection(Vector3.back).normalized;

        // Step 1: Jog "North" relative to the rotated frame
        float northToWalk = Mathf.Min(totalDistance, northTarget);
        personController.RotateTo(northWorld);
        yield return StartCoroutine(personController.Move(northWorld, northToWalk, speed));

        // Step 2: Then jog "South" relative to the rotated frame
        if (totalDistance > northTarget)
        {
            float remaining   = totalDistance - northTarget;
            float southToWalk = Mathf.Min(remaining, southTarget); // matches original problem setup
            personController.RotateTo(southWorld);
            yield return StartCoroutine(personController.Move(southWorld, southToWalk, speed));
        }

        // Wait a frame to ensure distance updates
        yield return null;

        // Results and feedback (kept from your original Q5 logic)
        if (Mathf.Approximately(totalDistance, correctDistance))
        {
            if (distanceTracker != null)
            {
                distanceTracker.SetDisplay(250f);
                distanceTracker.textGO.color = Color.green;
            }

            foreach (var popup in popups) popup.SetActive(true);
            modelController?.finishedEventChannel.RaiseEvent();
        }
        else if (totalDistance < 0)
        {
            errorEventChannel?.RaiseEvent(3);
            if (distanceTracker != null) distanceTracker.textGO.color = Color.red;
            Debug.Log("You've entered a negative distance.");
        }
        else if (totalDistance <= northTarget)
        {
            errorEventChannel?.RaiseEvent(0);
            if (distanceTracker != null) distanceTracker.textGO.color = Color.red;
            Debug.Log("Total distance is less than the north target.");
        }
        else if (totalDistance > northTarget && totalDistance < correctDistance)
        {
            errorEventChannel?.RaiseEvent(2);
            if (distanceTracker != null) distanceTracker.textGO.color = Color.red;
            Debug.Log("Total distance is above north target but below correct distance.");
        }
        else if (totalDistance > correctDistance)
        {
            errorEventChannel?.RaiseEvent(1);
            if (distanceTracker != null) distanceTracker.textGO.color = Color.red;
            Debug.Log("Total distance is greater than the correct distance.");
        }

        if (distanceTracker != null) distanceTracker.StopTracking();

        personController.PlayJoggingAnimation(false);
        isPlaying = false;
    }
}