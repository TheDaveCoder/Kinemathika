// using UnityEngine;
// using UnityEngine.XR.ARFoundation;
// using UnityEngine.XR.ARSubsystems;
// using System.Collections.Generic;


// public class ARTapToPlaceCar : MonoBehaviour
// {
//     [SerializeField] private ARRaycastManager raycaster;
//     [SerializeField] private Transform carRoot;


//     private static readonly List<ARRaycastHit> hits = new();


//     private void Reset()
//     {
//         raycaster = FindObjectOfType<ARRaycastManager>();
//     }


//     private void Update()
//     {
//         if (Input.touchCount == 0) return;
//         var touch = Input.GetTouch(0);
//         if (touch.phase != TouchPhase.Began) return;


//         if (raycaster.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
//         {
//             Pose pose = hits[0].pose;
//             carRoot.position = pose.position;
//             // Align forward with plane’s forward projection (optional)
//             Vector3 fwd = Vector3.ProjectOnPlane(Camera.main.transform.forward, pose.up).normalized;
//             if (fwd.sqrMagnitude > 1e-4f) carRoot.rotation = Quaternion.LookRotation(fwd, pose.up);
//         }
//     }


//     public void RotateCarRoot(float degrees)
//     {
//         if (carRoot == null) return;
//         carRoot.Rotate(Vector3.up, degrees, Space.World);
//     }
// }
