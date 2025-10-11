using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;

public class ARPlacementController : MonoBehaviour
{
    [SerializeField] private bool _isWindowsEditor = true;
    [SerializeField] private LevelHandle _levelHandle;
    [Header("UI References")]
    [SerializeField] private GameObject guideScanGO;
    [SerializeField] private GameObject guidePlaceGO;
    [SerializeField] private GameObject guideWallPlaceGO;
    [SerializeField] private GameObject ARPlacementControlsGO;
    [SerializeField] private GameObject ModelConnectorPF;

    [Header("AR Managers")]
    [SerializeField] private ARPlaneManager PlaneManager;
    [SerializeField] private ARRaycastManager RaycastManager;

    [Header("Asset References")]
    [SerializeField] private ArControlModeChannel ArCmChannel;
    [SerializeField] private ArPlayModeChannel ArPmChannel;
    [Header("Layers for Physics")]
    [SerializeField] private string _idealLayer = "IdealSimulation";
    [SerializeField] private string _userInteractibleLayer = "UserSimulation";
    [Header("Layers for Physics")]
    [SerializeField] private PlayingEventChannelSO playingEventChannelIdeal;
    [SerializeField] private FinishedEventChannelSO finishedEventChannelIdeal;
    // Player Prefs
    private bool _hideArPlacementHints = false;
    private GameObject _modelPrefab;
    // Spawned References
    private GameObject _spawnedPreview;
    private GameObject _spawnedConnector;
    private GameObject _spawnedIdeal;
    private GameObject _spawnedUserInteractible;
    private ARAnchor _anchor = null;

    // Private values
    private bool _isSetup = true;
    private bool _isTracking = true;
    private bool _spawnValid = false;
    private float _preferredRotation = 0f;
    private Vector2 _centerOfScreen;

    // Monobehavior Setup
    private void OnEnable()
    {
        // Channels
        ArCmChannel.OnEventRaised += EnableAdjustmentMode;

        // Process
        if (!PlaneManager || !RaycastManager)
            Debug.LogWarning("ARPlacementController: One or more AR managers are not assigned.");
        // Set Initial values
        _modelPrefab = _levelHandle.CurrentQuestion.model;
        _centerOfScreen = new Vector2(Screen.width / 2f, Screen.height / 2f);
        _spawnedPreview = Instantiate(_modelPrefab);
        _spawnedConnector = Instantiate(ModelConnectorPF);
        _spawnedPreview.SetActive(false);
        if (PlayerPrefs.HasKey("setting-hide-ar-hints"))
            _hideArPlacementHints = Convert.ToBoolean(PlayerPrefs.GetInt("setting-hide-ar-hints"));

        // Init guides
        if (_hideArPlacementHints)
        {
            guideScanGO.SetActive(false);
        }
        // Start adjustment mode
        EnableAdjustmentMode();
    }

    private void OnDestroy()
    {
        ArCmChannel.OnEventRaised -= EnableAdjustmentMode;
    }

    // Enable preview mode
    private void EnableAdjustmentMode()
    {
        PlaneManager.enabled = true;
        RaycastManager.enabled = true;
        if (_spawnedConnector)
        {
            _spawnedConnector.transform.SetParent(null);
            _spawnedConnector.SetActive(false);
            if (_spawnedIdeal) Destroy(_spawnedIdeal);
            if (_spawnedUserInteractible) Destroy(_spawnedUserInteractible);
        }
        SetAllPlanesState(true);
        SetUiState(true);
        _isTracking = true;
    }

    void Update()
    {
        if (_isTracking)
        {
            ArTracking();
        }
    }

    private void ArTracking()
    {
        var hits = new List<ARRaycastHit>();
        if (RaycastManager.Raycast(_centerOfScreen, hits, TrackableType.PlaneWithinPolygon))
        {
            // Show placement guides
            if (!_hideArPlacementHints)
            {
                if (_isSetup)
                {
                    _isSetup = false;
                    guideScanGO.SetActive(false);
                    guidePlaceGO.SetActive(true);
                }
            }

            // Normal process
            Pose hitPose = hits[0].pose;
            Vector3 surfaceNormal = hitPose.up;

            // Floor check
            bool isNotFloor = Vector3.Dot(surfaceNormal, Vector3.up) < 0.9f;
            if (isNotFloor)
            {
                _spawnedPreview.SetActive(false);
                _spawnValid = false;
                return;
            }

            Collider col = _spawnedPreview.GetComponentInChildren<Collider>();
            float modelHeight = col.bounds.size.y;
            float modelDepth = col.bounds.size.z;

            // Wall check
            RaycastHit wallHit;
            Vector3 forward = Quaternion.Euler(0, _preferredRotation, 0) * Vector3.forward;
            if (Physics.Raycast(hitPose.position, forward, out wallHit, modelDepth / 2f))
            {
                _spawnedPreview.SetActive(false);
                _spawnValid = false;
                return;
            }

            // Place normally
            _spawnValid = true;
            _spawnedPreview.SetActive(true);
            guideWallPlaceGO.SetActive(false); // Disable wall hint if active

            Vector3 pos = hitPose.position;
            pos.y += modelHeight / 2f; // place on top of floor
            _spawnedPreview.transform.position = pos;

            // Keep preferred Y rotation
            Vector3 euler = hitPose.rotation.eulerAngles;
            euler.y = _preferredRotation;
            _spawnedPreview.transform.rotation = Quaternion.Euler(euler);

        }
    }

    // Click Event Handlers
    // -----------------------------

    public void LockPosition()
    {
        if (!_spawnValid)
        {
            guideWallPlaceGO.SetActive(true);
            return;
        }

        // Destroy previous anchor if it exists
        if (_anchor)
        {
            Destroy(_anchor.gameObject);
            _anchor = null;
        }

        // Create new anchor GameObject at preview pose
        Pose previewPose = new Pose(_spawnedPreview.transform.position, _spawnedPreview.transform.rotation);
        GameObject anchorGO = new GameObject("ARAnchor");
        anchorGO.transform.position = previewPose.position;
        anchorGO.transform.rotation = previewPose.rotation;

        // Add ARAnchor component
        _anchor = anchorGO.AddComponent<ARAnchor>();

        // Spawn models as child of anchor
        _spawnedConnector.transform.SetParent(_anchor.transform);
        _spawnedConnector.transform.position = _anchor.transform.position;
        _spawnedConnector.transform.rotation = _anchor.transform.rotation;

        // Spawn Models
        SpawnModel();

        // Hide preview and AR Management UI
        _spawnedPreview.SetActive(false);
        SetUiState(false);

        // Stop adjustment mode and disable AR managers
        _isTracking = false;
        PlaneManager.enabled = false;
        RaycastManager.enabled = false;
        SetAllPlanesState(false);
        guidePlaceGO.SetActive(false);
        ArPmChannel.RaiseEvent();
    }

    public void RotateModel()
    {
        _preferredRotation = (_preferredRotation + 90f) % 360f;
    }

    // Utility functions
    // -----------------------------
    public void NextQuestionState()
    {
        // Update modal prefab
        _modelPrefab = _levelHandle.CurrentQuestion.model;
        // Clean up previous spawned models
        Transform previousPreviewTransform = _spawnedPreview.transform;
        if (_spawnedPreview) Destroy(_spawnedPreview);
        if (_spawnedIdeal) Destroy(_spawnedIdeal);
        if (_spawnedUserInteractible) Destroy(_spawnedUserInteractible);
        // Update new models
        _spawnedPreview = Instantiate(_modelPrefab);
        _spawnedPreview.transform.position = previousPreviewTransform.position;
        _spawnedPreview.transform.rotation = previousPreviewTransform.rotation;
        _spawnedPreview.SetActive(false);
        // Spawn new model
        SpawnModel();
    }

    public void ResetModel()
    {
        // Destroy previous spawned models
        Destroy(_spawnedIdeal);
        Destroy(_spawnedUserInteractible);
        // Spawn new models
        SpawnModel();
    }

    public void SpawnModel()
    {
        // Ideal Simulation
        _spawnedIdeal = Instantiate(_modelPrefab, _spawnedConnector.transform);
        int idealLayerId = LayerMask.NameToLayer(_idealLayer);
        if (idealLayerId != -1)
            SetLayerRecursively(_spawnedIdeal, idealLayerId);
        _spawnedIdeal.transform.position = _spawnedConnector.transform.position;
        _spawnedIdeal.transform.rotation = _spawnedConnector.transform.rotation;
        _spawnedIdeal.GetComponent<ModelController>().playingEventChannel = playingEventChannelIdeal;
        _spawnedIdeal.GetComponent<ModelController>().finishedEventChannel = finishedEventChannelIdeal;
        CleanIdealSimulation(_spawnedIdeal, 0.5f);
        // User Interactible Simulation
        _spawnedUserInteractible = Instantiate(_modelPrefab, _spawnedConnector.transform);
        int userLayerId = LayerMask.NameToLayer(_userInteractibleLayer);
        if (userLayerId != -1)
            SetLayerRecursively(_spawnedUserInteractible, userLayerId);
        _spawnedUserInteractible.transform.position = _spawnedConnector.transform.position;
        _spawnedUserInteractible.transform.rotation = _spawnedConnector.transform.rotation;
        // Refresh Materials
        if (_isWindowsEditor)
        {
            Debug.Log("Running on windows editor");
            StartCoroutine(RefreshMaterials());
        }
        _spawnedConnector.SetActive(true);
    }

    private void SetAllPlanesState(bool state)
    {
        foreach (ARPlane plane in PlaneManager.trackables)
        {
            plane.gameObject.SetActive(state);
        }
    }

    private void SetUiState(bool state)
    {
        ARPlacementControlsGO.SetActive(state);
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    private void CleanIdealSimulation(GameObject prefab, float transparency)
    {
        DisableBillboards(prefab);
        ApplyTransparency(prefab, transparency);
    }

    private void DisableBillboards(GameObject prefab)
    {
        foreach (Billboard go in prefab.GetComponentsInChildren<Billboard>(true))
        {
            go.gameObject.SetActive(false);
        }
    }

    private void ApplyTransparency(GameObject prefab, float transparency)
    {
        foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>())
        {
            Material mat = renderer.material;
            if (mat.HasProperty("_Color"))
            {
                Color color = mat.color;
                color.a = transparency;
                mat.color = color;

                // Ensure shader supports transparency
                mat.SetFloat("_Surface", 1);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }
        }

    }

    public IEnumerator RefreshMaterials()
    {
        yield return new WaitForEndOfFrame();
        Debug.Log("Refreshing materials");

        // Use FindObjectsByType with default flags
        var renderers = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        var skinnedRenderers = FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None);

        foreach (var meshRenderer in renderers)
        {
            foreach (var material in meshRenderer.materials)
            {
                material.shader = Shader.Find(material.shader.name);
            }
        }

        foreach (var skin in skinnedRenderers)
        {
            foreach (var material in skin.materials)
            {
                material.shader = Shader.Find(material.shader.name);
            }
        }
    }
}
