using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Q9PersonController))]
public class Q9PersonMove : MonoBehaviour
{
    [Header("Controller & Animation")]
    [SerializeField] private Q9PersonController personController;

    [Header("Path Settings")]
    [Tooltip("Distance walked west to the store (meters)")]
    [SerializeField] private float westDistance = 200f;

    [Tooltip("Distance walked east toward home (meters)")]
    [SerializeField] private float eastDistance = 100f;

    [Header("Movement Settings")]
    [Tooltip("Walking speed in meters per second")]
    [SerializeField] private float speed = 3f;

    [Tooltip("Pause between legs in seconds")]
    [SerializeField] private float pauseTime = 0.5f;

    [Header("Popup Event")]
    [Tooltip("Channel to signal Q9 popup when done")]

    [Header("Movement Frame (optional)")]
    [SerializeField] private Transform movementFrame;

    private FinishedEventChannelSO finishedChannel;

    private void Start()
    {
        StartCoroutine(WalkPath());
    }

    private IEnumerator WalkPath()
    {
         // Use the provided movementFrame; fall back to root or this transform
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        // Convert local forward/back to world directions that follow the frame rotation
        Vector3 rightWorld = frame.TransformDirection(Vector3.left).normalized;
        Vector3 leftWorld = frame.TransformDirection(Vector3.right).normalized;

        // ─── First leg: walk 200m west to the store ─────────────────
         personController.RotateTo(rightWorld);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(rightWorld, westDistance, speed);
        personController.PlayWalkingAnimation(false);

        yield return new WaitForSeconds(pauseTime);

        // ─── Second leg: walk 100m east toward home ──────────────────
        personController.RotateTo(leftWorld);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(leftWorld, eastDistance, speed);
        personController.PlayWalkingAnimation(false);

        // ─── Finished path, raise the Q9 completion event ───────────
        finishedChannel?.RaiseEvent();
    }
}
