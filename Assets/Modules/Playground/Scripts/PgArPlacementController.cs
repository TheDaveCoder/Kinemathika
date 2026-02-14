using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;

public class PgArPlacementController : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private PlaygroundHandle _playgroundHandle;
    [Header("UI References")]
    [SerializeField] private GameObject guideScanGO;
    [SerializeField] private GameObject guidePlaceGO;
    [SerializeField] private GameObject guideWallPlaceGO;
    [SerializeField] private GameObject ARPlacementControlsGO;
    [Header("Model Interfaces")]
    [SerializeField] private List<ModelInterfaceGroup> ModelConnectors;
    [Header("AR Managers")]
    [SerializeField] private ARPlaneManager PlaneManager;
    [SerializeField] private ARRaycastManager RaycastManager;

    [Header("Asset References")]
    [SerializeField] private ArControlModeChannel ArCmChannel;
    [SerializeField] private ArPlayModeChannel ArPmChannel;
    [Header("Layers for Physics")]
    [SerializeField] private PlayingEventChannelSO_Playground _playingEventChannel;
    [SerializeField] private FinishedEventChannelSO_Playground _finishedEventChannel;
    // Player Prefs
    private bool _hideArPlacementHints = false;
    private GameObject _modelPrefab;
    // Spawned References
    private GameObject _spawnedPreview;
    private GameObject _spawnedConnector;
    private GameObject _spawnedModel;
    private ARAnchor _anchor = null;

    // Private values
    private bool _isSetup = true;
    private bool _isTracking = true;
    private bool _spawnValid = false;
    private float _preferredRotation = 0f;
    private Vector2 _centerOfScreen;
    private Dictionary<string, GameObject> _modelConnectorDict = new Dictionary<string, GameObject>();
    private GameObject ModelConnectorPF;
    private void Awake()
    {
        // Setup model connector dictionary
        foreach (var group in ModelConnectors)
        {
            if (!_modelConnectorDict.ContainsKey(group.PlaygroundId))
            {
                _modelConnectorDict.Add(group.PlaygroundId, group.ModelInterfacePrefab);
            }
        }
    }
    // Monobehavior Setup
    private void OnEnable()
    {
        // Assign proper model connector
        string playgroundId = PlayerPrefs.GetString("playground-id-playing");
        if (_modelConnectorDict.ContainsKey(playgroundId))
        {
            ModelConnectorPF = _modelConnectorDict[playgroundId];
        }
        else
        {
            Debug.LogWarning($"ARPlacementController: No model connector found for playground ID: {playgroundId}.");
            ErrorExit();
        }
        // Channels
        ArCmChannel.OnEventRaised += EnableAdjustmentMode;

        // Process
        if (!PlaneManager || !RaycastManager)
            Debug.LogWarning("ARPlacementController: One or more AR managers are not assigned.");
        // Set Initial values
        _modelPrefab = _playgroundHandle.ModelPrefab;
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
            if (_spawnedModel) Destroy(_spawnedModel);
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

    public void ResetModel()
    {
        // Destroy previous spawned models
        Destroy(_spawnedModel);
        // Spawn new models
        SpawnModel();
    }

    public void SpawnModel()
    {
        _spawnedModel = Instantiate(_modelPrefab, _spawnedConnector.transform);
        _spawnedModel.transform.position = _spawnedConnector.transform.position;
        _spawnedModel.transform.rotation = _spawnedConnector.transform.rotation;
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

    private void ErrorExit()
    {
        PlayerPrefs.SetString("playground-id-playing", "");
        PlayerPrefs.Save();
        _initConnector.SwitchToChannel.RaiseEvent(
            new SwitchPayload("home", "playground")
        );
        _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Error loading playground model."));
        return;
    }
}

[System.Serializable]
public class ModelInterfaceGroup
{
    public string PlaygroundId;
    public GameObject ModelInterfacePrefab;
}