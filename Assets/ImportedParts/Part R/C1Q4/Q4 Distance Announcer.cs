using UnityEngine;

[RequireComponent(typeof(Q4TalkAnimator))]
public class DistanceAnnouncer : MonoBehaviour
{
    [Header("Model Connector")]
    [Tooltip("Provides access to the playingEventChannel")]
    [SerializeField] private ModelController modelConnector;

    [Header("Ball Tracking")]
    [SerializeField] private Transform ballTransform;
    [SerializeField] private float announceDistance = 15f;

    [Header("Popup")]
    [SerializeField] private GameObject popupCanvas;

    [Header("Talk Animator")]
    [SerializeField] private Q4TalkAnimator talkAnimator;

    // Event channel we’ll fetch from modelConnector
    private PlayingEventChannelSO playingChannel;

    private Vector3 _startPosition;
    private bool _hasAnnounced = false;

    void Awake()
    {
        // Grab the playing channel from your ModelController
        if (modelConnector != null)
        {
            playingChannel = modelConnector.playingEventChannel;
        }
        else
        {
            Debug.LogError($"[{name}] ModelController not assigned! Cannot auto-hide popup on answer.");
        }
    }

    void Start()
    {
        // Record start pos
        if (ballTransform == null)
        {
            Debug.LogWarning($"[{name}] ballTransform not assigned—defaulting to this GameObject.");
            ballTransform = transform;
        }
        _startPosition = ballTransform.position;

        // Initial popup state
        if (popupCanvas == null)
            Debug.LogError($"[{name}] popupCanvas reference is missing!");
        else
            popupCanvas.SetActive(false);

        // Talk animator fallback
        if (talkAnimator == null)
        {
            talkAnimator = GetComponent<Q4TalkAnimator>();
            if (talkAnimator == null)
                Debug.LogError($"[{name}] Q4TalkAnimator not found on this GameObject!");
        }
    }

    void OnEnable()
    {
        if (playingChannel != null)
            playingChannel.OnEventRaised += HandleStudentAnswer;
    }

    void OnDisable()
    {
        if (playingChannel != null)
            playingChannel.OnEventRaised -= HandleStudentAnswer;
    }

    void Update()
    {
        if (_hasAnnounced || ballTransform == null) return;

        float traveled = Vector3.Distance(_startPosition, ballTransform.position);
        if (traveled >= announceDistance)
        {
            _hasAnnounced = true;

            // Show the distance popup and trigger talk
            popupCanvas?.SetActive(true);
            talkAnimator?.Talk();
        }
    }

    private void HandleStudentAnswer(float userAnswer)
    {
        if (_hasAnnounced && popupCanvas != null)
        {
            popupCanvas.SetActive(false);
            Debug.Log($"[{name}] Distance announcer popup hidden on answer: {userAnswer}");
        }
    }
}
