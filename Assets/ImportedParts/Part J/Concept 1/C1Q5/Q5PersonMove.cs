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

    [SerializeField] private float maxInputDistance = 400f; // Maximum allowed input distance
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

        // Base speed without timeScale (will add timeScale during movement) - Same as Q1PersonMove
        float speed = 3f * constantMultiplier * distanceTracker.timeScale;

         // Start the jogging coroutine

        StartCoroutine(Jog(totalDistance * constantMultiplier, speed, totalDistance));
    }

    private IEnumerator Jog(float totalDistance, float speed, float rawUserInput)
    {
        float northTarget = 200f * constantMultiplier;
        float southTarget = 50f * constantMultiplier;
        float correctDistance = 250f * constantMultiplier;

        // Step 1: Walk North
        float northToWalk = Mathf.Min(totalDistance, northTarget);
        personController.RotateTo(Vector3.forward);
        yield return StartCoroutine(personController.Move(Vector3.forward, northToWalk, 
                                  speed * distanceTracker.timeScale));

        // Step 2: Walk South if possible
        if (totalDistance > northTarget)
        {
            float remaining = totalDistance - northTarget;
            float southToWalk = remaining;
            personController.RotateTo(Vector3.back);
            yield return StartCoroutine(personController.Move(Vector3.back, southToWalk, 
                                      speed * distanceTracker.timeScale));
        }

        // Wait a frame to ensure distance updates (like in Q1PersonMove)
        yield return null;

        if (Mathf.Approximately(totalDistance, correctDistance))
        {
            // Correct distance
            distanceTracker.SetDisplay(250f); // Force exact display like in Q1PersonMove
            foreach (var popup in popups)
            {
                popup.SetActive(true);
            }
            modelController.finishedEventChannel.RaiseEvent(); // Added from Q1PersonMove
            distanceTracker.textGO.color = Color.green; // Added from Q1PersonMove
        }
        else if (totalDistance < 0)
        {
            errorEventChannel?.RaiseEvent(3);
            Debug.Log("You've entered a negative distance.");
            distanceTracker.textGO.color = Color.red; // Added from Q1PersonMove
        }
        else if (totalDistance <= northTarget)
        {
            errorEventChannel?.RaiseEvent(0);
            Debug.Log("Total distance is less than the north target.");
            distanceTracker.textGO.color = Color.red; // Added from Q1PersonMove
        }
        else if (totalDistance > northTarget && totalDistance < correctDistance)
        {
            errorEventChannel?.RaiseEvent(2);
            Debug.Log("Total distance is above north target but below correct distance.");
            distanceTracker.textGO.color = Color.red; // Added from Q1PersonMove
        }
        else if (totalDistance > correctDistance)
        {
            errorEventChannel?.RaiseEvent(1);
            Debug.Log("Total distance is greater than the correct distance.");
            distanceTracker.textGO.color = Color.red; // Added from Q1PersonMove
        }

        if (distanceTracker != null)
        {
            distanceTracker.StopTracking();
        }
        personController.PlayJoggingAnimation(false);
        isPlaying = false;
    }
}