using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Q3PersonController))]
public class Q3PersonMove : MonoBehaviour
{
    public event Action OnReachedNorthEnd;
    public event Action OnReachedSouthEnd;
    
    [Header("Animation & Controller")]
    [SerializeField] private Q3PersonController personController;

    [Header("Leg Settings (meters & seconds)")]
    [SerializeField] private float northMeters = 50f;
    [SerializeField] private float southMeters = 23f;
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
        OnReachedNorthEnd?.Invoke();
        personController.PlayWalkingAnimation(false);

        yield return new WaitForSeconds(pauseTime);

        // ─── South leg ───────────────────────────────────
        personController.RotateTo(southWorld);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(southWorld, southMeters, speed);
        OnReachedSouthEnd?.Invoke();
        personController.PlayWalkingAnimation(false);
    }
}
