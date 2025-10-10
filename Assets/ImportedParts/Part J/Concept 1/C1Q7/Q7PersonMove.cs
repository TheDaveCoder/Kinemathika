using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Q7PersonMove : MonoBehaviour
{
    private bool isPlaying = false;
    [SerializeField] private Q7PersonController personController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private Q7DistanceTracker distanceTracker;

    private PlayingEventChannelSO playingEventChannel;
    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private List<GameObject> popups = new List<GameObject>();

    [Header("Movement Frame (optional)")]
    [Tooltip("Assign the rotated container (whole model). If null, falls back to scene root.")]
    [SerializeField] private Transform movementFrame;

    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person

    private void Start()
    {
        constantMultiplier *= (transform.parent != null ? transform.parent.localScale.x : 1f); // Same as Q1PersonMove
        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            errorEventChannel = modelController.errorEventChannel;
            if (playingEventChannel != null)
                playingEventChannel.OnEventRaised += HandlePlay;
        }
        else
        {
            Debug.LogWarning("ModelController is not assigned in Q7PersonMove.");
        }
    }

    void OnDestroy()
    {
        if (playingEventChannel != null)
        {
            playingEventChannel.OnEventRaised -= HandlePlay;
        }
    }

    private void HandlePlay(float totalDistance)
    {
        if (totalDistance < 0 && distanceTracker != null)
        {
            distanceTracker.SetDisplay(totalDistance);
        }

        isPlaying = true;
        personController.PlayJoggingAnimation(true);
        Debug.Log($"User entered total distance: {totalDistance} meters");

        // Apply timeScale once here (do not multiply again in Move)
        float timeScale = distanceTracker != null ? distanceTracker.timeScale : 1f;
        float speed = 3f * constantMultiplier * timeScale; // constant speed in m/s

        StartCoroutine(Jog(totalDistance * constantMultiplier, speed));
    }

    private IEnumerator Jog(float totalDistance, float speed)
    {
        float northTarget   = 100f * constantMultiplier;
        float eastTarget    = 60f  * constantMultiplier;
        float southTarget   = 100f * constantMultiplier;
        float westTarget    = 60f  * constantMultiplier; // New west target
        float forwardMax    = 100f * constantMultiplier; // Max forward if excess
        float correctDistance = northTarget + eastTarget + southTarget;

        float walked = 0f;

        // Use the rotated container (movement frame) for directions
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        Vector3 northWorld   = frame.TransformDirection(Vector3.forward).normalized;
        Vector3 eastWorld    = frame.TransformDirection(Vector3.right).normalized;
        Vector3 southWorld   = frame.TransformDirection(Vector3.back).normalized;
        Vector3 westWorld    = frame.TransformDirection(Vector3.left).normalized;
        Vector3 forwardWorld = northWorld; // "forward" excess follows rotated forward

        // Step 1: Walk North (relative to rotated frame)
        float northToWalk = Mathf.Min(totalDistance - walked, northTarget);
        if (northToWalk > 0f)
        {
            personController.RotateTo(northWorld);
            yield return StartCoroutine(personController.Move(northWorld, northToWalk, speed));
            walked += northToWalk;
        }

        // Step 2: Walk East
        float eastToWalk = Mathf.Min(totalDistance - walked, eastTarget);
        if (eastToWalk > 0f)
        {
            personController.RotateTo(eastWorld);
            yield return StartCoroutine(personController.Move(eastWorld, eastToWalk, speed));
            walked += eastToWalk;
        }

        // Step 3: Walk South
        float southToWalk = Mathf.Min(totalDistance - walked, southTarget);
        if (southToWalk > 0f)
        {
            personController.RotateTo(southWorld);
            yield return StartCoroutine(personController.Move(southWorld, southToWalk, speed));
            walked += southToWalk;
        }

        // Step 4: Walk West (up to 60m)
        float westToWalk = Mathf.Min(totalDistance - walked, westTarget);
        if (westToWalk > 0f)
        {
            personController.RotateTo(westWorld);
            yield return StartCoroutine(personController.Move(westWorld, westToWalk, speed));
            walked += westToWalk;
        }

        // Step 5: If remaining > 60m west, move excess forward (up to 100m)
        float remaining = totalDistance - (northTarget + eastTarget + southTarget + westTarget);
        if (remaining > 0f)
        {
            float forwardToWalk = Mathf.Min(remaining, forwardMax);
            personController.RotateTo(forwardWorld);
            yield return StartCoroutine(personController.Move(forwardWorld, forwardToWalk, speed));
            walked += forwardToWalk;
        }

        // Check if the distance is correct
        if (Mathf.Approximately(totalDistance, correctDistance))
        {
            foreach (var popup in popups) popup.SetActive(true);
            distanceTracker.textGO.color = Color.green;
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (totalDistance < 0)
        {
            errorEventChannel?.RaiseEvent(4);
            Debug.Log("You've entered a negative distance.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (totalDistance <= northTarget)
        {
            errorEventChannel?.RaiseEvent(0);
            Debug.Log("Total distance is less than or equal to the north target.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (totalDistance > northTarget && totalDistance <= northTarget + eastToWalk)
        {
            errorEventChannel?.RaiseEvent(2);
            Debug.Log("Between north and east target.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (totalDistance > northTarget + eastTarget && totalDistance < correctDistance)
        {
            errorEventChannel?.RaiseEvent(3);
            Debug.Log("Total distance is above east target but below correct distance.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (totalDistance > correctDistance)
        {
            errorEventChannel?.RaiseEvent(1);
            Debug.Log("Total distance is greater than the correct distance.");
            distanceTracker.textGO.color = Color.red;
        }

        if (distanceTracker != null) distanceTracker.StopTracking();

        personController.PlayJoggingAnimation(false);
        isPlaying = false;
    }
}