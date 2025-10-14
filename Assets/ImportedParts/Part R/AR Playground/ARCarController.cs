using UnityEngine;
using System.Collections.Generic;

public class ARCarController : MonoBehaviour
{
    [Header("Vehicle Settings")]
    public float maxMotorTorque = 1500f;
    public float maxSteeringAngle = 30f;

    [Header("Brakes")]
    public float maxBrakeTorque = 10000f;

    [Header("Center Of Mass")]
    public Vector3 centerOfMass;

    [Header("Wheels (optional)")]
    public List<PhysicsVehicleWheels> wheels; // if you don't use wheelcolliders, leave empty

    private float motorInput = 0f;
    private float steeringInput = 0f;
    private float brakeTorque = 0f;
    private Rigidbody rb;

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
        ApplyWheelForces();
    }

    private void ApplyWheelForces()
    {
        if (wheels == null) return;

        foreach (var wheel in wheels)
        {
            if (wheel.steering)
            {
                float steer = ((wheel.reverseTurn) ? -1f : 1f) * steeringInput * maxSteeringAngle;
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

    // Main API used by ARPlaygroundController:
    public void SetInstantSpeed(float speedMps)
    {
        if (rb == null) return;
        // use rb.velocity (standard). If your project uses Unity 6-style linearVelocity, replace accordingly.
        rb.linearVelocity = transform.forward * speedMps;
    }

    // Optional helpers (if you need later)
    public void SetBrake(bool engaged) => brakeTorque = engaged ? maxBrakeTorque : 0f;
    public void SetMotorInput(float normalized) => motorInput = Mathf.Clamp(normalized, -1f, 1f);
    public void SetSteeringInput(float normalized) => steeringInput = Mathf.Clamp(normalized, -1f, 1f);
}
