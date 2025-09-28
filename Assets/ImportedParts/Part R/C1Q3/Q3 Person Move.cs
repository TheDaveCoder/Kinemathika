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

    private void Start()
    {
        StartCoroutine(WalkNorthThenSouth());
    }

    private IEnumerator WalkNorthThenSouth()
    {
        // ─── North leg ───────────────────────────────────
        personController.RotateTo(Vector3.back);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(Vector3.back, northMeters, speed);
        OnReachedNorthEnd?.Invoke();
        personController.PlayWalkingAnimation(false);

        yield return new WaitForSeconds(pauseTime);

        // ─── South leg ───────────────────────────────────
        personController.RotateTo(Vector3.forward);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(Vector3.forward, southMeters, speed);
        OnReachedSouthEnd?.Invoke();
        personController.PlayWalkingAnimation(false);
    }
}
