using UnityEngine;
using System.Collections;

public class Q1PersonController : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string walkBool = "IsWalking";
    [SerializeField] private string hitTrigger = "IsHit";

    [Header("Physics (optional)")]
    [SerializeField] private Rigidbody rb; // if present and non-kinematic, will use MovePosition

    [HideInInspector] public bool hasHitTrashBin = false;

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

        while (moved < distance && !hasHitTrashBin)
        {
            float step = speed * Time.deltaTime;
            float remaining = distance - moved;
            if (step > remaining) step = remaining;

            if (rb != null && !rb.isKinematic)
            {
                // Physics-friendly movement
                rb.MovePosition(rb.position + dir * step);
            }
            else
            {
                // Transform-based movement
                transform.position += dir * step; // Space.World
            }

            moved += step;
            yield return null;
        }
    }

    public void PlayWalkingAnimation(bool walking)
    {
        if (animator && !string.IsNullOrEmpty(walkBool))
            animator.SetBool(walkBool, walking);
    }

    public void PlayHitAnimation()
    {
        if (animator && !string.IsNullOrEmpty(hitTrigger))
            animator.SetTrigger(hitTrigger);
    }
}