using UnityEngine;
using UnityEngine.Events;

// No Payload

[CreateAssetMenu(fileName = "GenericEventChannelSO", menuName = "SimulationTest_Raph/GenericEventChannelSO", order = 0)]
public class GenericEventChannelSO : ScriptableObject
{
    public UnityAction OnEventRaised;

    public void RaiseEvent()
    {
        OnEventRaised?.Invoke();
    }
}