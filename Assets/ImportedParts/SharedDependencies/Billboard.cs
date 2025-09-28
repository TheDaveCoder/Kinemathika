using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private BillboardType billboardType;

    [Header("Lock Rotation")]
    [SerializeField] private bool lockX;
    [SerializeField] private bool lockY;
    [SerializeField] private bool lockZ;

    [Header("Facing")]
    [Tooltip("Flip 180° around Y so front (+Z) faces the camera.")]
    [SerializeField] private bool faceCamera = true;

    private Vector3 originalRotation;

    public enum BillboardType { LookAtCamera, CameraForward };

    private void Awake()
    {
        originalRotation = transform.rotation.eulerAngles;
    }

    void LateUpdate()
    {
        var cam = Camera.main;
        if (!cam) return;

        switch (billboardType)
        {
            case BillboardType.LookAtCamera:
                transform.LookAt(cam.transform.position, Vector3.up);   // forward -> camera
                break;

            case BillboardType.CameraForward:
                // Use -camera.forward so our forward (+Z) faces the camera
                transform.rotation = Quaternion.LookRotation(-cam.transform.forward, Vector3.up);
                break;
        }

        if (faceCamera)
        {
            // Many TMP meshes are authored backwards relative to +Z; this corrects it
            transform.Rotate(0f, 180f, 0f, Space.Self);
        }

        // Axis locks
        Vector3 rot = transform.rotation.eulerAngles;
        if (lockX) rot.x = originalRotation.x;
        if (lockY) rot.y = originalRotation.y;
        if (lockZ) rot.z = originalRotation.z;
        transform.rotation = Quaternion.Euler(rot);
    }
}
