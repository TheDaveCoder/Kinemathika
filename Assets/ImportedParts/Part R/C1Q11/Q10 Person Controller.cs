using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Q10PersonController : MonoBehaviour
{
    public Animator animator;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private ModelController modelController;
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
            Debug.LogWarning("ErrorEventChannel is not assigned in Q2PersonController.");
        }
    }
    public void RotateTo(Vector3 worldDirection)
    {
        worldDirection.y = 0f; // keep upright
        if (worldDirection.sqrMagnitude < 1e-6f) return;
        transform.rotation = Quaternion.LookRotation(worldDirection, Vector3.up);
    }

    // Move along a world-space direction for a distance, at speed (m/s)
    public IEnumerator Move(Vector3 direction, float distance, float speed)
    {
        float moved = 0f;
        while (moved < distance)
        {
            float step = speed * Time.deltaTime;
            float remaining = distance - moved;

            if (step > remaining)
                step = remaining;

            transform.position += direction * step;
            moved += step;
            yield return null;
        }
    }
    public void PlayWalkingAnimation(bool isWalking)
    {
        animator?.SetBool("IsWalking", isWalking);
    }
}