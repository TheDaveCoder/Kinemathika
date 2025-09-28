using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonClick_SecondaryPF : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Init Connector")]
    private PlaySoundChannelSO _playSoundChannel;
    private RectTransform rectTransform;
    private Vector3 originalScale;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }

    public void UpdateChannels(InitConnector initConnector)
    {
        _playSoundChannel = initConnector.PlaySoundChannel;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        rectTransform.localScale = originalScale * 0.95f; // Scale down to 95%
                                                          // Raise click sound in event system
        _playSoundChannel.RaiseEvent("click_2");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        rectTransform.localScale = originalScale; // Restore original scale
    }
}
