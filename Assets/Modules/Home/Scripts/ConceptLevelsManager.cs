using UnityEngine;
using UnityEngine.Events;

public class LevelManager : MonoBehaviour
{
    public UnityAction<string, bool> OnEventRaised;
    void OnEnable()
    {
        OnEventRaised += HandleLevelButtonClick;
    }

    void HandleLevelButtonClick(string buttonId, bool isActive)
    {
        Debug.Log("Button Clicked!" + buttonId);
    }
}
