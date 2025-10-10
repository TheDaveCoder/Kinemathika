using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Q2PersonController))]
public class Q2PersonMove : MonoBehaviour
{
    [Header("Animation & Controller")]
    [SerializeField] private Q2PersonController personController;

    [Header("Leg Settings (meters & seconds)")]
    [SerializeField] private float northMeters = 25f;
    [SerializeField] private float southMeters = 25f;
    [SerializeField] private float speed = 3f;
    [SerializeField] private float pauseTime = 0.5f;

    [Header("Movement Frame (optional)")]
    [SerializeField] private Transform movementFrame;

    private void Start()
    {
        StartCoroutine(WalkNorthThenSouth());
    }

    private IEnumerator WalkNorthThenSouth()
    {
        // Use the provided movementFrame; fall back to root or this transform
        Transform frame = movementFrame != null ? movementFrame
                         : (transform.root != null ? transform.root : transform);

        // Convert local forward/back to world directions that follow the frame rotation
        Vector3 northWorld = frame.TransformDirection(Vector3.back).normalized;
        Vector3 southWorld = frame.TransformDirection(Vector3.forward).normalized;

        // ─── North leg ───────────────────────────────────
        personController.RotateTo(northWorld);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(northWorld, northMeters, speed);
        personController.PlayWalkingAnimation(false);

        // Pause at the north end
        yield return new WaitForSeconds(pauseTime);

        // ─── South leg ───────────────────────────────────
        
        
        personController.RotateTo(southWorld);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(southWorld, southMeters, speed);
        personController.PlayWalkingAnimation(false);
    }
}
