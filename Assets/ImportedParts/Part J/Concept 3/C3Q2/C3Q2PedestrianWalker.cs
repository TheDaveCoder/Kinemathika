using UnityEngine;
using System.Collections;

public class C3Q2PedestrianWalker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private C3Q2DriveScenario driveScenario;
    [SerializeField] private Transform personRoot;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform vehicleRoot; // assign the car's root transform here (no tags)

    [Header("Animation")]
    [SerializeField] private string walkBoolParameter = "IsWalking";
    [SerializeField] private string hitBoolParameter  = "IsHit";

    [Header("Walk Settings")]
    [SerializeField] private float walkDistance = 10f;                 // meters to walk when decel starts
    [SerializeField] private float walkSpeed = 1f;                      // m/s
    [SerializeField] private Vector3 localDirection = Vector3.forward;  // walking direction relative to person

    private bool isWalking = false;
    private bool isHit = false;
    private Coroutine walkCo;

    private void OnEnable()
    {
        if (driveScenario != null)
            driveScenario.onDecelerationStarted.AddListener(OnDecelerationStarted);
    }

    private void OnDisable()
    {
        if (driveScenario != null)
            driveScenario.onDecelerationStarted.RemoveListener(OnDecelerationStarted);

        StopWalkingImmediate();
    }

    private void OnDecelerationStarted()
    {
        if (!isWalking && !isHit) walkCo = StartCoroutine(WalkRoutine());
    }

    private IEnumerator WalkRoutine()
    {
        if (personRoot == null) yield break;
        isWalking = true;

        if (animator && !string.IsNullOrEmpty(walkBoolParameter))
            animator.SetBool(walkBoolParameter, true);

        Vector3 dir = personRoot.TransformDirection(localDirection);
        if (dir.sqrMagnitude < 1e-6f) dir = personRoot.forward;
        dir.Normalize();

        float traveled = 0f;

        while (traveled < walkDistance && !isHit)
        {
            float step = walkSpeed * Time.deltaTime;
            float move = Mathf.Min(step, walkDistance - traveled);
            personRoot.position += dir * move;
            traveled += move;
            yield return null;
        }

        if (animator && !string.IsNullOrEmpty(walkBoolParameter))
            animator.SetBool(walkBoolParameter, false);

        isWalking = false;
        walkCo = null;
    }

    // Trigger colliders
    private void OnTriggerEnter(Collider other) => TryHit(other.transform);

    // Non-trigger colliders
    private void OnCollisionEnter(Collision collision) => TryHit(collision.transform);

    private void TryHit(Transform other)
    {
        if (isHit || vehicleRoot == null || other == null) return;

        // Match against the exact assigned vehicle root (no tags)
        bool isVehicle =
            other == vehicleRoot ||
            other.root == vehicleRoot ||
            other.IsChildOf(vehicleRoot);

        if (!isVehicle) return;

        isHit = true;

        // Stop walking and set hit animation
        if (animator && !string.IsNullOrEmpty(walkBoolParameter))
            animator.SetBool(walkBoolParameter, false);

        if (animator && !string.IsNullOrEmpty(hitBoolParameter))
            animator.SetBool(hitBoolParameter, true);

        if (walkCo != null)
        {
            StopCoroutine(walkCo);
            walkCo = null;
        }

        isWalking = false;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        walkDistance = Mathf.Max(0f, walkDistance);
        walkSpeed = Mathf.Max(0f, walkSpeed);
        if (localDirection.sqrMagnitude < 1e-6f) localDirection = Vector3.forward;
    }
#endif

    private void StopWalkingImmediate()
    {
        if (walkCo != null)
        {
            StopCoroutine(walkCo);
            walkCo = null;
        }
        if (animator && !string.IsNullOrEmpty(walkBoolParameter))
            animator.SetBool(walkBoolParameter, false);
        isWalking = false;
    }
}