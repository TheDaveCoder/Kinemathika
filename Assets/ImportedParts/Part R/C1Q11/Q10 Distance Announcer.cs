using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Q10TalkAnimator))]
public class Q10DistanceAnnouncer : MonoBehaviour
{
    [Header("Model Connector")]
    [Tooltip("Provides access to the playingEventChannel")]
    [SerializeField] private ModelController modelConnector;

    [Header("Knight Tracking")]
    [SerializeField] private Transform knightTransform;
    [SerializeField] private float announceDistance = 1f;

    [Header("Popup")]
    [SerializeField] private GameObject popupCanvas;

    [Header("Talk Animator")]
    [SerializeField] private Q10TalkAnimator talkAnimator;

    [Header("Display Timing")]
    [Tooltip("How long (in seconds) the popup remains visible before auto‐hiding")]
    [SerializeField] private float displayDuration = 3f;

    private PlayingEventChannelSO playingChannel;
    private Vector3 _startPosition;
    private bool _hasAnnounced = false;
    private Coroutine _hideCoroutine;

    void Awake()
    {
        if (modelConnector != null)
            playingChannel = modelConnector.playingEventChannel;
        else
            Debug.LogError($"[{name}] ModelController not assigned! Cannot auto-hide popup on answer.");
    }

    void Start()
    {
        if (knightTransform == null)
        {
            Debug.LogWarning($"[{name}] knightTransform not assigned—defaulting to this GameObject.");
            knightTransform = transform;
        }
        _startPosition = knightTransform.position;

        if (popupCanvas == null)
            Debug.LogError($"[{name}] popupCanvas reference is missing!");
        else
            popupCanvas.SetActive(false);

        if (talkAnimator == null)
            talkAnimator = GetComponent<Q10TalkAnimator>();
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
        if (_hasAnnounced || knightTransform == null) return;

        float traveled = Vector3.Distance(_startPosition, knightTransform.position);
        if (traveled >= announceDistance)
        {
            _hasAnnounced = true;

            // Show the popup and trigger talk
            popupCanvas.SetActive(true);
            talkAnimator?.Talk();

            // Start auto‐hide timer
            _hideCoroutine = StartCoroutine(AutoHidePopup());
        }
    }

    private IEnumerator AutoHidePopup()
    {
        yield return new WaitForSeconds(displayDuration);
        if (popupCanvas != null)
            popupCanvas.SetActive(false);
    }

    private void HandleStudentAnswer(float userAnswer)
    {
        if (!_hasAnnounced) return;

        // Cancel the auto‐hide timer and hide immediately
        if (_hideCoroutine != null)
        {
            StopCoroutine(_hideCoroutine);
            _hideCoroutine = null;
        }

        if (popupCanvas != null)
            popupCanvas.SetActive(false);

        Debug.Log($"[{name}] Distance announcer popup hidden on answer: {userAnswer}");
    }
}
