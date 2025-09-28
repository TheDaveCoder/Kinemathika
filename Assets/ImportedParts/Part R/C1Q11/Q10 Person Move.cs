using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Q10PersonController))]
public class Q10PersonMove : MonoBehaviour
{
    [SerializeField] private Q10PersonController personController;  
    [SerializeField] private float sideLength = 100f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float pauseTime = 0.5f;
    private FinishedEventChannelSO finishedChannel;

    private void Start()
    {
        StartCoroutine(WalkSquare());
    }

    private IEnumerator WalkSquare()
    {
        // Define the four directions: north, east, south, west
        Vector3[] directions = {
            Vector3.back,
            Vector3.left,
            Vector3.forward,
            Vector3.right
        };

        // Loop through each leg
        foreach (var dir in directions)
        {
            // Face the direction and start walking
            personController.RotateTo(dir);
            personController.PlayWalkingAnimation(true);

            // Move the specified side length
            yield return personController.Move(dir, sideLength, speed);

            // Stop walking and pause
            personController.PlayWalkingAnimation(false);
            yield return new WaitForSeconds(pauseTime);
        }

        // Finished the square, raise Q10 popup event
        finishedChannel?.RaiseEvent();
    }
}
