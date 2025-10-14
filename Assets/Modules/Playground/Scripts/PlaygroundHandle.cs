using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
public class PlaygroundHandle : MonoBehaviour
{

    [Header("AR Managers")]
    [SerializeField] private ARPlaneManager _planeManager;
    [SerializeField] private ARSession _arSession;
    [SerializeField] private ARCameraManager _arCamera;
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private PlaygroundAssetHandle _playgroundAssetHandle;
    [SerializeField] private GameObject NextProcess;
    public GameObject ModelPrefab { get; private set; }
    // Curretn Question Information

    void OnEnable()
    {
        Debug.Log("Playground Handle: Setting up level handle...");
        ModelPrefab = _playgroundAssetHandle.PlaygroundModel;
        Debug.Log($"Playground Handle: {ModelPrefab}");
        NextProcess.SetActive(true);
        _initConnector.LoadingEndChannel.RaiseEvent();
    }

    public void ExitAR()
    {
        // Disable plane detection
        if (_planeManager != null)
        {
            _planeManager.enabled = false;

            // Destroy all spawned planes
            foreach (var plane in _planeManager.trackables)
            {
                Destroy(plane.gameObject);
            }
        }

        // Reset AR Session
        if (_arSession != null)
        {
            _arSession.enabled = false;
        }
        if (_arCamera != null)
        {
            _arCamera.enabled = false;
        }

        StartCoroutine(WaitForCleanup());
    }

    private IEnumerator WaitForCleanup()
    {
        Debug.Log("Running cleanup routine...");

        // Wait for AR components to finish cleanup
        yield return new WaitForEndOfFrame();

        // Force garbage collection
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();

        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForEndOfFrame();
        }
        Debug.Log("AR cleanup completed");

        // Now exit playmode
        ExitPlayMode();
    }

    private void ExitPlayMode()
    {
        Debug.Log("Exiting playground after cleanup");
        _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playground"));
    }
}
