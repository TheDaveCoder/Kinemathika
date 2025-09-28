using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonClick_Secondary : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Init Connector")]
    public InitConnector _initConnector;
    private PlaySoundChannelSO _playSoundChannel;
    private RectTransform rectTransform;
    private Vector3 originalScale;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }

    void OnEnable()
    {
        _playSoundChannel = _initConnector.PlaySoundChannel;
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
