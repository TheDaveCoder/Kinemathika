using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Events/Finished Event Channel Playground")]
public class FinishedEventChannelSO_Playground : ScriptableObject
{
    public UnityAction OnEventRaised;

    public void RaiseEvent()
    {
        OnEventRaised?.Invoke();
    }
}
