using UnityEngine;
using TMPro;

public class ARHudController : MonoBehaviour
{
    [Header("Assign TMP Texts")]
    [SerializeField] private TMP_Text hudTimeText; // format mm:ss:ff
    [SerializeField] private TMP_Text hudVText;    // v = ...
    [SerializeField] private TMP_Text hudAText;    // a = ...

    private void Reset()
    {
        // try auto-find common names (optional convenience)
        if (hudTimeText == null) hudTimeText = transform.Find("Time Display")?.GetComponent<TMP_Text>();
        if (hudVText == null) hudVText = transform.Find("Speed/Velocity Display")?.GetComponent<TMP_Text>();
        if (hudAText == null) hudAText = transform.Find("Acceleration Display")?.GetComponent<TMP_Text>();
    }

    public void SetInitialInputs(float initialVelocity, float acceleration)
    {
        SetHudV(initialVelocity);
        SetHudA(acceleration);
        SetHudTime(0f);
    }

    public void UpdateLive(float elapsedTime, float currentVelocity)
    {
        SetHudTime(elapsedTime);
        SetHudV(currentVelocity);
    }

    public void ResetHUD()
    {
        SetHudTime(0f);
        SetHudV(0f);
        SetHudA(0f);
    }

    private void SetHudTime(float seconds)
    {
        if (hudTimeText == null) return;
        int mins = (int)(seconds / 60f);
        int secs = (int)(seconds % 60f);
        int hund = (int)((seconds - Mathf.Floor(seconds)) * 100f);
        hudTimeText.text = $"{mins:00}:{secs:00}:{hund:00}";
    }

    private void SetHudV(float v)
    {
        if (hudVText == null) return;
        hudVText.text = $"v = {v:F2} m/s";
    }

    private void SetHudA(float a)
    {
        if (hudAText == null) return;
        hudAText.text = $"a = {a:F2} m/s²";
    }
}
