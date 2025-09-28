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

    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person
    private void Start()
    {
        constantMultiplier *= transform.parent.localScale.x; // Same as Q1PersonMove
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
    private void HandlePlay(float totalDistance)
    {
        if (totalDistance < 0 && distanceTracker != null)
        {
            distanceTracker.SetDisplay(totalDistance);
        }

        isPlaying = true;
        personController.PlayJoggingAnimation(true);
        Debug.Log($"User entered total distance: {totalDistance} meters");

        float speed = 3f * constantMultiplier * distanceTracker.timeScale; // constant speed in m/s

        StartCoroutine(Jog(totalDistance * constantMultiplier, speed));
    }

    private IEnumerator Jog(float totalDistance, float speed)
{
    float northTarget = 100f * constantMultiplier;
    float eastTarget = 60f * constantMultiplier;
    float southTarget = 100f * constantMultiplier;
    float westTarget = 60f * constantMultiplier; // New west target
    float forwardMax = 100f * constantMultiplier; // Max forward if excess
    float correctDistance = northTarget + eastTarget + southTarget ;

    float walked = 0f;

    // Step 1: Walk North
    float northToWalk = Mathf.Min(totalDistance - walked, northTarget);
    if (northToWalk > 0)
    {
        personController.RotateTo(Vector3.forward);
        yield return StartCoroutine(personController.Move(Vector3.forward, northToWalk, speed * distanceTracker.timeScale));
        walked += northToWalk;
    }

    // Step 2: Walk East
    float eastToWalk = Mathf.Min(totalDistance - walked, eastTarget);
    if (eastToWalk > 0)
    {
        personController.RotateTo(Vector3.right);
        yield return StartCoroutine(personController.Move(Vector3.right, eastToWalk, speed * distanceTracker.timeScale));
        walked += eastToWalk;
    }

    // Step 3: Walk South
    float southToWalk = Mathf.Min(totalDistance - walked, southTarget);
    if (southToWalk > 0)
    {
        personController.RotateTo(Vector3.back);
        yield return StartCoroutine(personController.Move(Vector3.back, southToWalk, speed * distanceTracker.timeScale));
        walked += southToWalk;
    }

    // Step 4: Walk West (up to 60m)
    float westToWalk = Mathf.Min(totalDistance - walked, westTarget);
    if (westToWalk > 0)
    {
        personController.RotateTo(Vector3.left);
        yield return StartCoroutine(personController.Move(Vector3.left, westToWalk, speed * distanceTracker.timeScale));
        walked += westToWalk;
    }

    // Step 5: If remaining > 60m west, move excess forward (up to 100m)
    float remaining = totalDistance - (northTarget + eastTarget + southTarget + westTarget);
    if (remaining > 0)
    {
        float forwardToWalk = Mathf.Min(remaining, forwardMax);
        personController.RotateTo(Vector3.forward);
        yield return StartCoroutine(personController.Move(Vector3.forward, forwardToWalk, speed * distanceTracker.timeScale));
        walked += forwardToWalk;
    }

        // Check if the distance is correct
        if (Mathf.Approximately(totalDistance, correctDistance))
        {
            // Correct distance
            foreach (var popup in popups)
            {
                popup.SetActive(true);
            }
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
    if (distanceTracker != null)
    {
        distanceTracker.StopTracking();
    }
    personController.PlayJoggingAnimation(false);
    isPlaying = false;
}

}

