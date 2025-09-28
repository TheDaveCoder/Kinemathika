using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Q1PersonController : MonoBehaviour
{
    public Animator animator;
    private Vector3 startPosition;
    private Quaternion startRotation;
    public bool hasHitTrashBin = false;

    private ErrorEventChannelSO errorEventChannel;
    [SerializeField] private ModelController modelController;
    [SerializeField] private Q1DistanceTracker distanceTracker;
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
            Debug.LogWarning("ErrorEventChannel is not assigned in Q1PersonController.");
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

    public IEnumerator Move(Vector3 direction, float distance, float speed, float timeScale = 1.0f)
    {
        float moved = 0f;
        while (moved < distance && !hasHitTrashBin)
        {
            float step = speed * Time.deltaTime * timeScale;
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
        animator?.SetFloat("Speed", isWalking ? distanceTracker.timeScale : 1f );
    }

    public void PlayHitAnimation()
    {
        animator?.SetTrigger("IsHit");
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Don't use tag-based detection, but keep method for compatibility
        if (!hasHitTrashBin && ShouldTriggerCollision(collision.gameObject))
        {
            hasHitTrashBin = true;
            PlayHitAnimation();
            errorEventChannel?.RaiseEvent(2);
            popups.ForEach(popup => popup.SetActive(true));
            Debug.Log("Person collided with obstacle!");
        }
    }

    private bool ShouldTriggerCollision(GameObject obj)
    {
        // Check by name (if you still want some object-based collision)
        if (obj.name.Contains("Trash") || obj.name.Contains("Bin") || obj.name.Contains("Obstacle"))
            return true;
            
        // Or use layer if you prefer
        // return obj.layer == LayerMask.NameToLayer("Obstacles");
        
        return false;
    }
}