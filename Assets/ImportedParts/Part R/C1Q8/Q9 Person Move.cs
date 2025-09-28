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

    private FinishedEventChannelSO finishedChannel;

    private void Start()
    {
        StartCoroutine(WalkPath());
    }

    private IEnumerator WalkPath()
    {
        // ─── First leg: walk 200m west to the store ─────────────────
        personController.RotateTo(Vector3.right);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(Vector3.right, westDistance, speed);
        personController.PlayWalkingAnimation(false);

        yield return new WaitForSeconds(pauseTime);

        // ─── Second leg: walk 100m east toward home ──────────────────
        personController.RotateTo(Vector3.left);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(Vector3.left, eastDistance, speed);
        personController.PlayWalkingAnimation(false);

        // ─── Finished path, raise the Q9 completion event ───────────
        finishedChannel?.RaiseEvent();
    }
}
