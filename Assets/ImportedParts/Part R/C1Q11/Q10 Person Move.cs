using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Q10PersonController))]
public class Q10PersonMove : MonoBehaviour
{
    [SerializeField] private Q10PersonController personController;  
    [SerializeField] private float sideLength = 100f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float pauseTime = 0.5f;

    [Header("Movement Frame (optional)")]
    [Tooltip("If set, the square path follows this transform's rotation.")]
    [SerializeField] private Transform movementFrame;

    private FinishedEventChannelSO finishedChannel;

    private void Start()
    {
        StartCoroutine(WalkSquare());
    }

    private IEnumerator WalkSquare()
    {
        // Choose the frame to derive world directions from
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        // Directions relative to the chosen frame
        Vector3 north = frame.TransformDirection(Vector3.forward).normalized;
        Vector3 east  = frame.TransformDirection(Vector3.right).normalized;
        Vector3 south = frame.TransformDirection(Vector3.back).normalized;
        Vector3 west  = frame.TransformDirection(Vector3.left).normalized;

        Vector3[] directions = {north, east, south, west};

        foreach (var dir in directions)
        {
            personController.RotateTo(dir);
            personController.PlayWalkingAnimation(true);

            yield return personController.Move(dir, sideLength, speed);

            personController.PlayWalkingAnimation(false);
            yield return new WaitForSeconds(pauseTime);
        }

        finishedChannel?.RaiseEvent();
    }
}
