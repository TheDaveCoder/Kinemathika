using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class Q3WavingAnimator : MonoBehaviour
{
    [Tooltip("Bool parameter in Animator that drives the wave state")]
    [SerializeField] private string waveParam = "IsWaving";

    [Tooltip("How long (in seconds) the wave animation should play")]
    [SerializeField] private float waveDuration = 2f;

    private Animator _animator;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Triggers the wave animation and auto‐resets after waveDuration.
    /// </summary>
    public void Wave()
    {
        StopAllCoroutines();
        _animator.SetBool(waveParam, true);
        StartCoroutine(ResetWaveAfterDelay());
    }

    private IEnumerator ResetWaveAfterDelay()
    {
        yield return new WaitForSeconds(waveDuration);
        _animator.SetBool(waveParam, false);
    }
}
