using UnityEngine;

public class SimSvController : MonoBehaviour
{
    public float SimulationMultiplier = 1;
    [SerializeField] private VehicleSvController vehicleController;
    [SerializeField] private SimUiSvController simUiController;
    void OnEnable()
    {
        transform.parent.gameObject.GetComponent<ModelControllerSv>().playingEventChannel.OnEventRaised += HandleStartSimulation;
    }

    void OnDestroy()
    {
        transform.parent.gameObject.GetComponent<ModelControllerSv>().playingEventChannel.OnEventRaised -= HandleStartSimulation;
    }

    public void HandleStartSimulation(SvPayload payload)
    {
        float speed = payload.distance / payload.time;
        vehicleController.StartSimulation(speed, payload.direction);
        simUiController.StartSimulation(payload.distance, payload.direction, payload.time);
    }

    public void StopSimulation()
    {
        vehicleController.StopSimulation();
    }
}
