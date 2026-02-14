using System.Collections;
using UnityEngine;

public class VehicleSvController : MonoBehaviour
{
    [SerializeField] private SimSvController simSvController;
    private PhysicsVehicleDriver physicsVehicleDriver;
    private Rigidbody vehicleRigidbody;
    private float simulationMultiplier = 1f;
    private float speed = 0f;
    public void OnEnable()
    {
        physicsVehicleDriver = GetComponent<PhysicsVehicleDriver>();
        vehicleRigidbody = GetComponent<Rigidbody>();
        if (simSvController != null)
        {
            simulationMultiplier = simSvController.SimulationMultiplier;
        }
    }
    public void StartSimulation(float speed, SvDirection direction)
    {
        this.speed = speed;
        float yaw = 0f;
        switch (direction)
        {
            case SvDirection.North: yaw = 0f; break;
            case SvDirection.East: yaw = 90f; break;
            case SvDirection.South: yaw = 180f; break;
            case SvDirection.West: yaw = 270f; break;
        }

        // Apply rotation
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Apply instant linear velocity in the forward direction
        if (vehicleRigidbody != null)
        {
            vehicleRigidbody.linearVelocity = transform.forward * speed * simulationMultiplier;
            vehicleRigidbody.angularVelocity = Vector3.zero;
        }

        // For testing: stop simulation after 5 seconds
        // StartCoroutine(testTimer());
    }

    public void StopSimulation()
    {
        if (vehicleRigidbody != null || physicsVehicleDriver != null)
        {
            physicsVehicleDriver.SetBrake(true);
            // Reduce velocity to a percentage so wheel brakes can effectively slow the vehicle
            if (vehicleRigidbody != null)
            {
                vehicleRigidbody.linearVelocity = Vector3.zero;
                vehicleRigidbody.angularVelocity = Vector3.zero;
            }
        }
    }

    // Testing
    private IEnumerator testTimer()
    {
        yield return new WaitForSeconds(5f);
        StopSimulation();
    }
}
