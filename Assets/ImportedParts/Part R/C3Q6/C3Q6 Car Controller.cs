using UnityEngine;
using System.Collections.Generic;

public class C3Q6PhysicsVehicleDriver : MonoBehaviour 
{
    [Header("Vehicle Settings")]
    public float maxMotorTorque = 1500f;
    public float maxSteeringAngle = 30f;

    [Header("Brakes")]
    public float maxBrakeTorque = 10000f;

    [Header("Center Of Mass")]
    public Vector3 centerOfMass;

    [Header("Wheels")]
    public List<PhysicsVehicleWheels> wheels;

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

    public void SetInstantSpeed(float speedMps)
    {
        if (rb != null)
        {
            rb.linearVelocity = transform.forward * speedMps;
        }
    }

    public float GetCurrentSpeed()
    {
        if (rb != null)
        {
            return rb.linearVelocity.magnitude;
        }
        return 0f;
    }
}