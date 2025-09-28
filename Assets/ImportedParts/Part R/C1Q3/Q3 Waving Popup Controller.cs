using UnityEngine;

public class WavingPopupController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Q3PersonMove   personMove;       // Jasmine’s mover
    [SerializeField] private Q3WavingAnimator wavingAnimator;   // Jean’s wave driver
    [SerializeField] private Transform       jasmineTransform;
    [SerializeField] private GameObject      callFriendCanvas;

    private void Start()
    {
        // Initially hide the popup
        callFriendCanvas?.SetActive(false);

        if (personMove != null)
        {
            personMove.OnReachedNorthEnd += HandleNorthReached;
            personMove.OnReachedSouthEnd += HandleSouthReached;
        }
    }

    private void OnDestroy()
    {
        if (personMove != null)
        {
            personMove.OnReachedNorthEnd -= HandleNorthReached;
            personMove.OnReachedSouthEnd -= HandleSouthReached;
        }
    }

    private void HandleNorthReached()
    {
        // 1) Rotate Jean to face Jasmine
        if (wavingAnimator != null && jasmineTransform != null)
        {
            Transform jeanT = wavingAnimator.transform;
            Vector3 dir = jasmineTransform.position - jeanT.position;
            dir.y = 0;
            jeanT.rotation = Quaternion.LookRotation(dir);
        }

        // 2) Show popup & play wave simultaneously
        callFriendCanvas?.SetActive(true);
        wavingAnimator?.Wave();
    }

    private void HandleSouthReached()
    {
        // Hide popup once Jasmine returns to 23m
        callFriendCanvas?.SetActive(false);
    }
}
