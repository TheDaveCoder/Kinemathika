using UnityEngine;

public class Q4PersonAnimator : MonoBehaviour
{
    private Animator animator;
    public float kickDuration = 1.2f; // Match this to your kick animation length

    void Start()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogError("Animator component not found on Q4 Person.");
            return;
        }

        // Start in Kick state
        animator.SetBool("HasKicked", false);
        Debug.Log("Q4 Person: Kick animation started.");

        // Schedule transition to Idle
        Invoke(nameof(TriggerIdle), kickDuration);
    }

    void TriggerIdle()
    {
        animator.SetBool("HasKicked", true);
        Debug.Log("Q4 Person: Kick complete. Transitioning to Idle.");
    }
}
