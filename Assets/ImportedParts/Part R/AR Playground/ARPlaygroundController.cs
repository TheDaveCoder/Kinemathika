using UnityEngine;
using System.Collections;

public class ARPlaygroundController : MonoBehaviour
{
    [Header("Vehicle")]
    [SerializeField] private ARCarController vehicleDriver; // assign ARCarController component (instance)
    [SerializeField] private Transform carRoot;

    [Header("Event Channels")]
    [SerializeField] private Pg_Ac_ModelController _modelController;
    private PlayingEventChannelSO_Playground playingEventChannel;
    private FinishedEventChannelSO_Playground finishedEventChannel; // optional

    [Header("HUD")]
    [SerializeField] private ARHudController hudController; // assign your HUD GameObject (ARHudController component)

    [Header("Options")]
    [SerializeField, Min(0.01f)] private float timeScale = 1f;
    [SerializeField] private bool stopPhysicsAtEnd = true;

    private Coroutine simCo;
    private Vector3 startPos;
    private Quaternion startRot;

    private void Awake()
    {
        if (carRoot != null)
        {
            startPos = carRoot.position;
            startRot = carRoot.rotation;
        }


        if (hudController == null)
            Debug.LogWarning("[ARPlaygroundController] hudController is NOT assigned!");
    }

    private void OnEnable()
    {
        // Set playing event channel and finished event channel
        playingEventChannel = _modelController.playingEventChannel;
        finishedEventChannel = _modelController.finishedEventChannel;
        // playing event channel
        if (playingEventChannel != null)
        {
            playingEventChannel.OnEventRaised += OnPlayRequested;
            Debug.Log("[ARPlaygroundController] Subscribed to playingEventChannel");
        }
        else
        {
            Debug.LogWarning("[ARPlaygroundController] playingEventChannel is NOT assigned!");
        }
    }

    private void OnDestroy()
    {
        if (playingEventChannel != null)
            playingEventChannel.OnEventRaised -= OnPlayRequested;
    }

    // Called when Test_SimController raises the event
    private void OnPlayRequested(PlaygroundInputData data)
    {
        Debug.Log($"[ARPlaygroundController] OnPlayRequested received. v={data.velocity} a={data.acceleration} t={data.time}");

        if (simCo != null) StopCoroutine(simCo);

        // show inputs on HUD immediately
        if (hudController != null)
        {
            Debug.Log("[ARPlaygroundController] Setting HUD initial inputs");
            hudController.SetInitialInputs(data.velocity, data.acceleration);
        }

        ResetVehiclePose();
        simCo = StartCoroutine(Simulate(data.velocity, data.acceleration, data.time));
    }

    private IEnumerator Simulate(float v0, float a, float tTotal)
    {
        Debug.Log("[ARPlaygroundController] Simulation started");
        float t = 0f;
        float v = v0;

        // initial HUD update
        if (hudController != null) hudController.UpdateLive(t, v);

        while (t < tTotal)
        {
            float dt = Mathf.Min(Time.deltaTime * timeScale, tTotal - t);
            v = v + a * dt;

            if (vehicleDriver != null)
            {
                vehicleDriver.SetInstantSpeed(v);
            }
            else
            {
                // debug hint
                Debug.LogWarning("[ARPlaygroundController] vehicleDriver is null - no physics will be applied.");
            }

            t += dt;

            if (hudController != null) hudController.UpdateLive(t, v);

            yield return null;
        }

        float vf = v0 + a * tTotal;

        if (stopPhysicsAtEnd && vehicleDriver != null)
        {
            vehicleDriver.SetInstantSpeed(0f);
        }

        // final HUD
        if (hudController != null) hudController.UpdateLive(tTotal, vf);

        // finished event
        if (finishedEventChannel != null) finishedEventChannel.RaiseEvent();

        Debug.Log("[ARPlaygroundController] Simulation finished");
        simCo = null;
    }

    // public reset so Test_SimController can call this
    public void ResetPlayground()
    {
        if (simCo != null)
        {
            StopCoroutine(simCo);
            simCo = null;
        }

        ResetVehiclePose();

        if (hudController != null)
            hudController.ResetHUD();
    }

    // If you instantiate the car at runtime, call this to set the driver:
    public void SetVehicleDriver(ARCarController driver)
    {
        vehicleDriver = driver;
        if (vehicleDriver != null)
        {
            Debug.Log("[ARPlaygroundController] vehicleDriver auto-assigned to spawned instance.");
            if (carRoot == null)
                carRoot = vehicleDriver.transform;
        }
    }

    private void ResetVehiclePose()
    {
        if (carRoot != null)
        {
            carRoot.position = startPos;
            carRoot.rotation = startRot;
        }

        if (vehicleDriver != null)
        {
            var rb = vehicleDriver.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // using Unity 6 style property if available; try both to be safe
                #if UNITY_6 || UNITY_2024_6_OR_NEWER
                try { rb.linearVelocity = Vector3.zero; } catch { rb.velocity = Vector3.zero; }
                #else
                rb.linearVelocity = Vector3.zero;
                #endif

                rb.angularVelocity = Vector3.zero;
            }
            vehicleDriver.SetInstantSpeed(0f);
        }
    }
}
