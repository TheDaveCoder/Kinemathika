using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Events/Playing Event Channel Playground")]
public class PlayingEventChannelSO_Playground : ScriptableObject
{
    public UnityAction<PlaygroundInputData> OnEventRaised;

    public void RaiseEvent(PlaygroundInputData data)
    {
        OnEventRaised?.Invoke(data);
    }
}
