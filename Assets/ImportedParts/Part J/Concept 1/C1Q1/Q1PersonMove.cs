using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Q1PersonMove : MonoBehaviour
{
    private bool isPlaying = false;
    [SerializeField] private Q1PersonController personController;
    [SerializeField] private ModelController modelController;
    [SerializeField] private Q1DistanceTracker distanceTracker;
    private PlayingEventChannelSO playingEventChannel;
    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private List<GameObject> popups = new List<GameObject>();

    float constantMultiplier = 0.3f; // Adjust this multiplier to change the speed of the person
    float collisionThreshold = 130.1f; // Threshold for playing hit animation

    private void Start()
    {
        constantMultiplier *= transform.parent.localScale.x; // Adjust based on parent scale
        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            errorEventChannel = modelController.errorEventChannel;
            playingEventChannel.OnEventRaised += HandlePlay;
        }
        else
        {
            Debug.LogWarning("ModelController is not assigned in Q1PersonMove.");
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
        personController.PlayWalkingAnimation(true);
        Debug.Log($"User entered total distance: {totalDistance} meters");

        // Base speed without timeScale (will add timeScale during movement)
        float speed = 3f * constantMultiplier * distanceTracker.timeScale;

        // Check if input exceeds threshold to trigger hit animation
        if (totalDistance >= collisionThreshold)
        {
            Debug.Log($"Input {totalDistance} exceeds threshold {collisionThreshold}. Will trigger hit animation.");
        }

        StartCoroutine(Walk(totalDistance * constantMultiplier, speed, totalDistance));
    }

    private IEnumerator Walk(float totalDistance, float speed, float rawUserInput)
    {
        float eastTarget = 80f * constantMultiplier;
        float northTarget = 50f * constantMultiplier;
        float correctDistance = 130f * constantMultiplier;

        // Step 1: Walk East - Apply timeScale like in C2Q4PersonMove
        float eastToWalk = Mathf.Min(totalDistance, eastTarget);
        personController.RotateTo(Vector3.right);
        // Use timeScale from distanceTracker as a multiplier, just like in C2Q4
        yield return StartCoroutine(personController.Move(Vector3.right, eastToWalk, 
                                    speed * distanceTracker.timeScale));

        // Step 2: Walk North if possible - Apply timeScale like in C2Q4PersonMove
        if (totalDistance > eastTarget)
        {
            float remaining = totalDistance - eastTarget;
            float northToWalk = Mathf.Min(remaining, northTarget);
            personController.RotateTo(Vector3.forward);
            yield return StartCoroutine(personController.Move(Vector3.forward, northToWalk, 
                                      speed * distanceTracker.timeScale));
        }

        // Step 3: Check if we need to trigger hit animation based on raw input
        if (rawUserInput >= collisionThreshold)
        {
            personController.PlayHitAnimation();
            personController.hasHitTrashBin = true;
            popups.ForEach(popup => popup.SetActive(true));
            Debug.Log($"Hit animation played because answer {rawUserInput} is >= {collisionThreshold}");
            
            if (distanceTracker != null)
            {
                distanceTracker.StopTracking();
            }
        }
        else if (totalDistance > correctDistance)
        {
            float overrunDistance = totalDistance - correctDistance;
            personController.RotateTo(Vector3.forward);
            yield return StartCoroutine(personController.Move(Vector3.forward, overrunDistance, 
                                      speed * distanceTracker.timeScale));
        }

        // Wait a frame to ensure distance updates (like in C2Q4)
        yield return null;

        personController.PlayWalkingAnimation(false);

        // Error logic
        if (totalDistance < 0)
        {
            errorEventChannel?.RaiseEvent(3);
            Debug.Log("You've entered a negative distance.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (Mathf.Approximately(totalDistance, correctDistance))
        {
            // Correct distance - Force exact display like in C2Q4
            distanceTracker.SetDisplay(130f);
            distanceTracker.textGO.color = Color.green;
            modelController.finishedEventChannel.RaiseEvent();
        }
        else if (totalDistance <= eastTarget)
        {
            errorEventChannel?.RaiseEvent(0);
            Debug.Log("Total distance is less than the east target.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (totalDistance > eastTarget && totalDistance < correctDistance)
        {
            errorEventChannel?.RaiseEvent(1);
            Debug.Log("Total distance is above east target but below correct distance.");
            distanceTracker.textGO.color = Color.red;
        }
        else if (totalDistance > correctDistance || rawUserInput >= collisionThreshold)
        {
            errorEventChannel?.RaiseEvent(2);
            Debug.Log("Total distance is greater than the correct distance or exceeds collision threshold.");
            distanceTracker.textGO.color = Color.red;
        }

        personController.hasHitTrashBin = false;
        isPlaying = false;
    }
}