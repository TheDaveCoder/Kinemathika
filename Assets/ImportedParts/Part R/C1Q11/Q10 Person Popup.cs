using UnityEngine;
using TMPro;

[RequireComponent(typeof(Animator))]
public class Q10PersonPopup : MonoBehaviour
{
    [SerializeField] private ModelController modelConnector;
    [SerializeField] private Q10TalkAnimator talkAnimator;
    private FinishedEventChannelSO finishedChannel;
    private PlayingEventChannelSO playingChannel;
    private ErrorEventChannelSO errorChannel;

    private Animator _animator;
    private bool _unlocked;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        playingChannel = modelConnector.playingEventChannel;
        errorChannel = modelConnector.errorEventChannel;
        finishedChannel = modelConnector.finishedEventChannel;
    }

    void OnEnable()
    {
        playingChannel.OnEventRaised += HandleAnswer;
    }

    void OnDisable()
    {
        playingChannel.OnEventRaised -= HandleAnswer;
    }


    private void HandleAnswer(float userAnswer)
    {
        Debug.Log("User Answer: " + userAnswer);
        talkAnimator.Talk();
        if (userAnswer > 0f)
        {
            errorChannel.RaiseEvent(0);
        }
        else if (userAnswer < 0f)
        {
            errorChannel.RaiseEvent(1);
        }
        else
        {
            finishedChannel.RaiseEvent();
        }
    }
    

}