using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class Q4TalkAnimator : MonoBehaviour
{
    [Tooltip("Name of the Animator bool parameter controlling talking")]
    [SerializeField] private string talkParam = "IsTalking";
    
    [Tooltip("How long the talk animation should play before resetting")]
    [SerializeField] private float talkDuration = 2f;
    
    public float TalkDuration => talkDuration;    // ← Public getter

    private Animator _animator;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Talk()
    {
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
