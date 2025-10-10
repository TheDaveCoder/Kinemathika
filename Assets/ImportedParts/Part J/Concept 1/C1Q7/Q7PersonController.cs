using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Q7PersonController : MonoBehaviour
{
    public Animator animator;

    [Header("Physics (optional)")]
    [SerializeField] private Rigidbody rb; // if present and non-kinematic, uses MovePosition

    private Vector3 startPosition;
    private Quaternion startRotation;

    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private ModelController modelController;
    [SerializeField] private Q7DistanceTracker distanceTracker;
    [SerializeField] private List<GameObject> popups = new List<GameObject>();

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
            Debug.LogWarning("ModelController is not assigned in Q7PersonController.");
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
            float step = speed * Time.deltaTime;
            float remaining = distance - moved;
            if (step > remaining) step = remaining;

            if (rb != null && !rb.isKinematic)
            {
                rb.MovePosition(rb.position + dir * step); // physics-friendly
            }
            else
            {
                transform.position += dir * step;          // world-space move
            }

            moved += step;
            yield return null;
        }
    }

    public void PlayJoggingAnimation(bool isJogging)
    {
        if (!animator) return;
        animator.SetBool("IsJogging", isJogging);
        if (distanceTracker != null)
            animator.SetFloat("Speed", isJogging ? distanceTracker.timeScale : 1f);
    }
}