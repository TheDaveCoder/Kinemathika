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
            Debug.LogWarning("ErrorEventChannel is not assigned in Q3PersonController.");
        }
    }
    public void RotateTo(Vector3 direction)
    {
        if (direction == Vector3.right)
            transform.rotation = Quaternion.Euler(0, 90, 0);
        else if (direction == Vector3.left)
            transform.rotation = Quaternion.Euler(0, -90, 0);
        else if (direction == Vector3.forward)
            transform.rotation = Quaternion.Euler(0, 0, 0);
        else if (direction == Vector3.back)
            transform.rotation = Quaternion.Euler(0, 180, 0);
    }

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