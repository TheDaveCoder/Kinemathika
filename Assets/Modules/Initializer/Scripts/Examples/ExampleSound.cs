using UnityEngine;

public class ExampleSound : MonoBehaviour
{
    [SerializeField] private PlaySoundChannelSO playSoundChannelSO;

    public void ButtonClicked()
    {
        playSoundChannelSO.RaiseEvent("click_1");
    }
}
