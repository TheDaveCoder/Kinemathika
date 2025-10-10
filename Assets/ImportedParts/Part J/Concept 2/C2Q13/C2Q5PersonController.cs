using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class C2Q5PersonController : MonoBehaviour
{
    public Animator animator;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private ModelController modelController;
    [SerializeField] private C2Q5CountUpTimer countUp;
    [SerializeField] private List<GameObject> popups = new List<GameObject>();

    [Header("Physics (optional)")]
    [SerializeField] private Rigidbody rb;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        if (modelController != null)
        {
            errorEventChannel = modelController?.errorEventChannel;
        }
        else
        {
            Debug.LogWarning("ErrorEventChannel is not assigned in C2Q5PersonController.");
        }
    }

    // Face a world-space direction (derived from the rotated container)
    public void RotateTo(Vector3 worldDirection)
    {
        worldDirection.y = 0f; // keep upright
        if (worldDirection.sqrMagnitude < 1e-6f) return;
        transform.rotation = Quaternion.LookRotation(worldDirection, Vector3.up);
    }

    // Move along a world-space direction for a distance, at speed (m/s)
    public IEnumerator Move(Vector3 worldDirection, float distance, float speed)
    {
        if (speed <= 0f || distance <= 0f) yield break;

        Vector3 dir = worldDirection;
        dir.y = 0f;
        if (dir.sqrMagnitude < 1e-6f) yield break;
        dir.Normalize();

        float moved = 0f;
        while (moved < distance)
        {
            float step = speed * Time.unscaledDeltaTime;
            float remaining = distance - moved;
            if (step > remaining) step = remaining;

            if (rb != null && !rb.isKinematic)
                rb.MovePosition(rb.position + dir * step);
            else
                transform.position += dir * step;

            moved += step;
            yield return null;
        }
    }

    public void PlayJoggingAnimation(bool isJogging)
    {
        animator?.SetBool("IsJogging", isJogging);
        animator?.SetFloat("Speed", isJogging ? countUp.timeScale : 1f);
    }
}