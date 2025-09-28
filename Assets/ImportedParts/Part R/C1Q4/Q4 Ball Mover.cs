using UnityEngine;

public class BallMover : MonoBehaviour
{
    public float distance = 50f;
    public float speed = 10f;
    public float delayBeforeStart = 2f; // Delay in seconds

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool movingForward = true;
    private bool movementComplete = false;
    private bool movementStarted = false;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos + transform.forward * distance;

        // Start movement after delay
        Invoke(nameof(BeginMovement), delayBeforeStart);
        Debug.Log($"Ball movement will begin after {delayBeforeStart} seconds.");
    }

    void BeginMovement()
    {
        movementStarted = true;
        Debug.Log("Ball movement started.");
    }

    void Update()
    {
        if (!movementStarted || movementComplete) return;

        float step = speed * Time.deltaTime;

        if (movingForward)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, step);
            if (Vector3.Distance(transform.position, targetPos) < 0.01f)
            {
                movingForward = false;
                Debug.Log("Ball reached forward position. Returning...");
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, step);
            if (Vector3.Distance(transform.position, startPos) < 0.01f)
            {
                movementComplete = true;
                Debug.Log("Ball returned to start. Displacement = 0 meters.");
            }
        }

        // Rotate only while moving
        if (!movementComplete)
            transform.Rotate(Vector3.right, speed * 10 * Time.deltaTime);
    }
}
