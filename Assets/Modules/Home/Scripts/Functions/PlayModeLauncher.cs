using TMPro;
using UnityEngine;

public class PlayModeLauncher : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    private string problemId;
    public void SetProblemId(string problemId) { this.problemId = problemId; }

    public void LaunchLevel()
    {
        PlayerPrefs.SetString("problem-id-playing", problemId);
        PlayerPrefs.Save();
        _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("playmode", "home"));
    }
}
