using TMPro;
using UnityEngine;

public class PlayManager : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private GameObject LevelPanel;
    [SerializeField] private TMP_Text LevelTitle;
    [SerializeField] private TMP_Text LevelDesc;
    public PlayButtonChannelSO playButtonChannel;
    private string _problemId;

    public void Start()
    {
        playButtonChannel.OnEventRaised += HandlePlay;
        LevelPanel.SetActive(false);
    }

    public void OnDestroy()
    {
        playButtonChannel.OnEventRaised -= HandlePlay;
    }

    private void HandlePlay(PlayBtnClickPL playBtnClickPL)
    {
        if (playBtnClickPL.State == "locked")
        {
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "Level Locked", "Unlock previous levels to proceed."));
            return;
        }
        // Set UI
        LevelTitle.text = playBtnClickPL.ProblemTitle;
        LevelDesc.text = playBtnClickPL.ProblemDesc;
        _problemId = playBtnClickPL.ProblemId;
        LevelPanel.SetActive(true);
    }

    // Panel Click Handlers
    public void LaunchLevel()
    {
        PlayerPrefs.SetString("problem-id-playing", _problemId);
        _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("playmode", "home"));
    }

    public void CloseLevelDetails()
    {
        LevelTitle.text = "Sample Title";
        LevelDesc.text = "Sample Description";
        _problemId = "";
        LevelPanel.SetActive(false);
    }
}
