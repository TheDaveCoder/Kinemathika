using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonClick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Init Connector")]
    [SerializeField] private InitConnector _initConnector;
    private PlaySoundChannelSO _playSoundChannel;
    private RectTransform textRectTransform;
    private Vector2 originalPosition;

    void Start()
    {
        textRectTransform = GetComponentInChildren<TMP_Text>().rectTransform;

        if (textRectTransform != null)
        {
            // Adjust the text position to simulate a pressed effect
            originalPosition = textRectTransform.anchoredPosition;
        }
    }

    void OnEnable()
    {
        if (_initConnector)
        {
            _playSoundChannel = _initConnector.PlaySoundChannel;
        }
        else
        {
            Debug.Log("Button Click: Please drag an Init Connector reference");
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (textRectTransform != null)
        {
            // Adjust the text position to simulate a pressed effect
            textRectTransform.anchoredPosition = new Vector2(0, -2);
            // raise click sound in event system
            _playSoundChannel.RaiseEvent("click_1");
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (textRectTransform != null)
        {
            // Restore the original text position
            textRectTransform.anchoredPosition = originalPosition;
        }
    }
}
