using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using System.Collections;
using System;

public class TestModel : MonoBehaviour
{
    [SerializeField] private ARRaycastManager RaycastManager;
    [SerializeField] private GameObject modelPrefab;
    private GameObject _spawnedPreview;
    private Vector2 _centerOfScreen;
    void Awake()
    {
        if (!RaycastManager)
            Debug.LogWarning("ARPlacementController: One or more AR managers are not assigned.");
        // Set Initial values
        _centerOfScreen = new Vector2(Screen.width / 2f, Screen.height / 2f);
        _spawnedPreview = Instantiate(modelPrefab);
        _spawnedPreview.SetActive(false);
    }

    void Update()
    {
        var hits = new List<ARRaycastHit>();
        if (RaycastManager.Raycast(_centerOfScreen, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            // Place normally
            _spawnedPreview.SetActive(true);
            Vector3 pos = hitPose.position;
            _spawnedPreview.transform.position = pos;

            // Keep preferred Y rotation
            Vector3 euler = hitPose.rotation.eulerAngles;
            _spawnedPreview.transform.rotation = Quaternion.Euler(euler);

        }
    }
}
