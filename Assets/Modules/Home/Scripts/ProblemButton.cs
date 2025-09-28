using TMPro;
using UnityEngine;

public class ProblemButton : MonoBehaviour
{
    public PlayButtonChannelSO playButtonChannel;
    public string ProblemId;
    public string State;
    [Header("UI References")]
    public TMP_Text problemTitle;
    public TMP_Text problemDesc;

    public void ButtonClicked()
    {
        playButtonChannel.RaiseEvent(new PlayBtnClickPL(ProblemId, problemTitle.text, problemDesc.text, State));
        Debug.Log("Attempted to Press Button: " + ProblemId);
    }

}
