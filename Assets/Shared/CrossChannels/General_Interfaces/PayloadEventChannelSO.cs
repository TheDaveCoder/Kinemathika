using UnityEngine;
using UnityEngine.Events;

// No Payload

[CreateAssetMenu(fileName = "PayloadEventChannelSO", menuName = "SimulationTest_Raph/PayloadEventChannelSO", order = 0)]
public abstract class PayloadEventChannelSO<T> : ScriptableObject
{
    public UnityAction<T> OnEventRaised;

    public void RaiseEvent(T payload)
    {
        OnEventRaised?.Invoke(payload);
    }
}