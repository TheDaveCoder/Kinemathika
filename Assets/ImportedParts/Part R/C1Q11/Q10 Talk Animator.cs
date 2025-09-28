using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class Q10TalkAnimator : MonoBehaviour
{
    [Tooltip("Name of the Animator bool parameter controlling talking")]
    [SerializeField] private string talkParam = "IsTalking";
    
    [Tooltip("How long the talk animation should play before resetting")]
    [SerializeField] private float talkDuration = 2f;

    private Animator _animator;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Trigger the talking animation and automatically reset after talkDuration.
    /// </summary>
    public void Talk()
    {
        // Stop any in-flight resets so we don't cut off a new Talk() prematurely
        StopAllCoroutines();
        _animator.SetBool(talkParam, true);
        StartCoroutine(ResetTalkAfterDelay());
    }

    private IEnumerator ResetTalkAfterDelay()
    {
        yield return new WaitForSeconds(talkDuration);
        _animator.SetBool(talkParam, false);
    }
}
