using UnityEngine;
using System.Collections;

public class C2Q3DriveScenario : MonoBehaviour 
{
    [SerializeField] private C2Q3PhysicsVehicleDriver vehicleDriver; 
    [SerializeField] private ModelController modelController;
    [SerializeField] private C2Q3CountUpTimer countUp; 

    [SerializeField] private float speed = 0f;
    private PlayingEventChannelSO playingEventChannel;


    private void Start()
    {
        if (modelController)
        {
            playingEventChannel = modelController.playingEventChannel;
            playingEventChannel.OnEventRaised += HandlePlay;
        }
    }

    private void OnDestroy()
    {
        if (modelController)
        {
            playingEventChannel.OnEventRaised -= HandlePlay;
        }
    }

    private void HandlePlay(float answer)
    {
            if (countUp)
        {
            // Start fresh at 00:00:00, real-time speed (1x)
            answer *= countUp.GetTimeScale();
            countUp.ConfigureAndStartUp(0, 0, 0,  answer, startNow: true);
        }

        // NEW: if answer < 0, force only 10 m backward;
        // For the textbook problem: 83m in 5s
        float runDistance = (answer < 0f) ? 10f : 50f; // keep your backward-shortcut rule
        float expectedSeconds = 3f;

        // Tell the driver what the correct speed is (so it can judge the user's answer).
        vehicleDriver.ConfigureTargetByDistanceAndTime(runDistance, expectedSeconds);

        StartCoroutine(RunScenario(answer, runDistance));
    }

    private IEnumerator RunScenario(float speed, float distance)
    {
        // 0.5 instant velocity
        vehicleDriver.MoveInstantSpeed(speed, distance);
        yield return new WaitUntil(() => !vehicleDriver.IsDriving);

        // 1.Drive forward 10 meters at 5 m / s
        // vehicleDriver.DriveForDistance(speed, distance);
        // yield return new WaitUntil(() => !vehicleDriver.IsDriving);

        // 2. Turn right gently for 5 meters
        // vehicleDriver.DriveForDistanceWithSteering(speed, distance, 0.5f);
        // yield return new WaitUntil(() => !vehicleDriver.IsDriving);

        // 3. Drive backward 3 meters at 2 m/s
        // vehicleDriver.DriveForDistance(-0.1f, 3f);
        // yield return new WaitUntil(() => !vehicleDriver.IsDriving);

        Debug.Log("Scenario complete!");
    }
}
