using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Q2PersonController))]
public class Q2PersonMove : MonoBehaviour
{
    [Header("Animation & Controller")]
    [SerializeField] private Q2PersonController       personController;

    [Header("Leg Settings (meters & seconds)")]
    [SerializeField] private float                    northMeters  = 25f;
    [SerializeField] private float                    southMeters  = 25f;
    [SerializeField] private float                    speed        = 3f;
    [SerializeField] private float                    pauseTime    = 0.5f;

    private void Start()
    {
        StartCoroutine(WalkNorthThenSouth());
    }

    private IEnumerator WalkNorthThenSouth()
    {
        // ─── North leg ───────────────────────────────────
        personController.RotateTo(Vector3.back);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(Vector3.back, northMeters, speed);
        personController.PlayWalkingAnimation(false);

        // Pause at the north end
        yield return new WaitForSeconds(pauseTime);

        // ─── South leg ───────────────────────────────────
        personController.RotateTo(Vector3.forward);
        personController.PlayWalkingAnimation(true);
        yield return personController.Move(Vector3.forward, southMeters, speed);
        personController.PlayWalkingAnimation(false);
    }
}
