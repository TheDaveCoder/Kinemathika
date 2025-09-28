using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class C2Q3PhysicsVehicleDriver : MonoBehaviour 
{
    [Header("Vehicle Settings")]
    public float maxMotorTorque = 1500f;
    public float maxSteeringAngle = 30f;

    [Header("Brakes")]
    public float maxBrakeTorque = 10000f;

    [Header("Center Of Mass")]
    public Vector3 centerOfMass;

    [Header("Damping Override (Unity 6)")]
    [SerializeField] private bool neutralizeDampingDuringRun = true; // set true for timing tests

    [Header("Wheels")]
    public List<PhysicsVehicleWheels> wheels;

    private float motorInput = 0f;
    private float steeringInput = 0f;
    private float brakeTorque = 0f;
    private Rigidbody rb;

    private bool _isDrivingDistance = false;
    private Vector3 _startPosition;

    public bool IsDriving => _isDrivingDistance;

    [SerializeField] private C2Q3CountUpTimer countUp; 
    [SerializeField] private ModelController modelController;

    // Expected/correct speed for this scenario (e.g., 200 m / 12 s = 16.6667 m/s)
    [Header("Target (Correct Answer)")] 
    [SerializeField] private float targetSpeed = 0f;
    
    private ErrorEventChannelSO errorEventChannel;
    private float answer = 0f;

    private bool isStopped = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.centerOfMass = centerOfMass;
        }
    }


    void FixedUpdate()
    {
        if (isStopped && rb != null)
        {
            SetBrake(true);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            isStopped = false;
        }
        // Put this before ApplyWheelForces();
        if (countUp != null) countUp.TickFixed(Time.fixedDeltaTime);
        ApplyWheelForces();
    }

    private void ApplyWheelForces()
    {
        foreach (var wheel in wheels)
        {
            if (wheel.steering)
            {
                float steer = ((wheel.reverseTurn) ? -1 : 1) * steeringInput * maxSteeringAngle;
                wheel.leftWheel.steerAngle = wheel.rightWheel.steerAngle = steer;
            }

            if (wheel.motor)
            {
                wheel.leftWheel.motorTorque = wheel.rightWheel.motorTorque = motorInput * maxMotorTorque;
            }

            wheel.leftWheel.brakeTorque = wheel.rightWheel.brakeTorque = brakeTorque;

            VisualizeWheel(wheel);
        }
    }

    private void VisualizeWheel(PhysicsVehicleWheels wheelPair)
    {
        Quaternion rot;
        Vector3 pos;

        wheelPair.leftWheel.GetWorldPose(out pos, out rot);
        wheelPair.leftWheelMesh.transform.position = pos;
        wheelPair.leftWheelMesh.transform.rotation = rot;

        wheelPair.rightWheel.GetWorldPose(out pos, out rot);
        wheelPair.rightWheelMesh.transform.position = pos;
        wheelPair.rightWheelMesh.transform.rotation = rot;
    }

    public void SetMotorInput(float value)
    {
        motorInput = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteeringInput(float value)
    {
        steeringInput = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetBrake(bool engaged)
    {
        brakeTorque = engaged ? maxBrakeTorque : 0f;
    }

    public void DriveForDistance(float speedMps, float distanceMeters)
    {
        if (_isDrivingDistance) return;
        StartCoroutine(DriveDistanceRoutine(speedMps, distanceMeters));
    }

    public void DriveForDistanceWithSteering(float speedMps, float distanceMeters, float steeringNormalized)
    {
        if (_isDrivingDistance) return;
        StartCoroutine(DriveDistanceWithSteeringRoutine(speedMps, distanceMeters, steeringNormalized));
    }

    // Helper to set the correct answer from distance & time
    public void ConfigureTargetByDistanceAndTime(float distanceMeters, float seconds)
    {
        targetSpeed = distanceMeters / Mathf.Max(seconds, 1e-4f);
    }

    private IEnumerator DriveDistanceRoutine(float speedMps, float distanceMeters)
    {
        _isDrivingDistance = true;
        _startPosition = transform.position;

        float direction = Mathf.Sign(speedMps);
        float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(speedMps) / 10f);

        SetMotorInput(direction * normalizedSpeed);
        SetSteeringInput(0);
        SetBrake(false);

        while (Vector3.Distance(_startPosition, transform.position) < distanceMeters)
        {
            yield return null;
        }

        SetMotorInput(0);
        SetSteeringInput(0);
        SetBrake(true);

        _isDrivingDistance = false;
    }

    private IEnumerator DriveDistanceWithSteeringRoutine(float speedMps, float distanceMeters, float steeringNormalized)
    {
        _isDrivingDistance = true;
        _startPosition = transform.position;

        float direction = Mathf.Sign(speedMps);
        float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(speedMps) / 10f);

        SetMotorInput(direction * normalizedSpeed);
        SetSteeringInput(steeringNormalized);
        SetBrake(false);

        while (Vector3.Distance(_startPosition, transform.position) < distanceMeters)
        {
            yield return null;
        }

        SetMotorInput(0);
        SetSteeringInput(0);
        SetBrake(true);

        _isDrivingDistance = false;
    }

    public void MoveInstantSpeed(float speedMps, float distanceMeters)
    {
        answer = speedMps;
        if (_isDrivingDistance) return;
        StartCoroutine(MoveInstantSpeedForDistance(speedMps, distanceMeters));
    }

    private IEnumerator MoveInstantSpeedForDistance(float speedMps, float distanceMeters)
    {
        _isDrivingDistance = true;
        _startPosition = transform.position;
        // if speed is negative (backward), force only 8 m distance
        if (speedMps < 0f) distanceMeters = 8f;
        // Reject zero speed early
        if (Mathf.Approximately(speedMps, 0f))
        {
            SetInstantSpeed(0f);
            _isDrivingDistance = false;
            yield break;
        }

        // Optional: neutralize damping for the timed segment to keep velocity exact (Unity 6)
        float oldLinearDamping  = 0f;
        float oldAngularDamping = 0f;

        if (rb != null && neutralizeDampingDuringRun)
        {
            oldLinearDamping  = rb.linearDamping;
            oldAngularDamping = rb.angularDamping;

            rb.linearDamping  = 0f;   
            rb.angularDamping = 0f;  
        }


        // Start timing exactly with motion
        if (countUp != null) countUp.StartTimer();

        float traveled = 0f;
        while (traveled < distanceMeters)
        {
            // Physics-aligned loop
            yield return new WaitForFixedUpdate();

            // Keep velocity constant each physics step
            if (rb != null)
            {
                rb.linearVelocity = transform.forward * speedMps; // Unity 6 property name
            }

            // Integrate path length, not displacement
            traveled += Mathf.Abs(speedMps) * Time.fixedDeltaTime;
        }

        // Stop motion
        SetInstantSpeed(0f);

        // Restore original damping (Unity 6)
        if (rb != null && neutralizeDampingDuringRun)
        {
            rb.linearDamping  = oldLinearDamping;
            rb.angularDamping = oldAngularDamping;
        }


        // Stop timing exactly on a physics tick
        if (countUp != null) countUp.StopTimer();

        if (countUp != null) countUp.RefreshLabelFinal(true);

        // Round both to 2 decimals so "16.67" is recognized as correct.
        float userRounded   = Mathf.Round(answer * 100f) / 100f;
        float targetRounded = Mathf.Round(targetSpeed * 100f) / 100f;

        Debug.Log("Answer: " + answer);
        Debug.Log("Target Speed (correct): " + targetSpeed);

        // Ordering of checks matches your original intent:
        if (answer < 0f)
        {
            Debug.Log("Non-positive");
            modelController.errorEventChannel.RaiseEvent(4);
            countUp.timeLabel.color = Color.red;
        }
        else if (Mathf.Approximately(userRounded, targetRounded))
        {
            Debug.Log("Success");
            modelController.finishedEventChannel.RaiseEvent();
            countUp.timeLabel.color = Color.green;
        }
         else if (answer >= 16f && answer < 16.67f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(3);
            countUp.timeLabel.color = Color.red;
        }
        else if (answer < targetSpeed && answer > 0f)
        {
            Debug.Log("Less Than");
            modelController.errorEventChannel.RaiseEvent(0);
            countUp.timeLabel.color = Color.red;
        }
        else if (answer > 16.67f && answer <= 17.3f)
        {
            Debug.Log("Close!");
            modelController.errorEventChannel.RaiseEvent(2);
            countUp.timeLabel.color = Color.red;
        }
        else // answer > targetSpeed
        {
            Debug.Log("Greater Than");
            modelController.errorEventChannel.RaiseEvent(1);
            countUp.timeLabel.color = Color.red;
        }

        _isDrivingDistance = false;
    }


    private void SetInstantSpeed(float speedMps)
    {
        Debug.Log("Speed Mps: " + speedMps);
        Debug.Log("Transform Forward: " + transform.forward * speedMps);
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speedMps;
            Debug.Log("Linear Velocity: " + rb.linearVelocity);
            if (speedMps == 0f)
            {
                isStopped = true;

            }
        }


    }
    
    
}
