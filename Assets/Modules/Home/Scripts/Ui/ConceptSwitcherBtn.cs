using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class ConceptSwitcherBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Init Connector")]
    public InitConnector _initConnector;
    [SerializeField] private GameObject conceptImageGO;
    [SerializeField] private float offset = 1;
    private PlaySoundChannelSO _playSoundChannel;
    private Vector2 originalPosition;
    private Vector2 originalTextPosition;
    private RectTransform conceptTransform;
    private RectTransform textRectTransform;

    void Start()
    {
        if (conceptImageGO != null)
        {
            // Adjust the image position to simulate a pressed effect
            conceptTransform = conceptImageGO.GetComponent<RectTransform>();
            originalPosition = conceptTransform.anchoredPosition;
        }

        try
        {
            textRectTransform = GetComponentInChildren<TMP_Text>().rectTransform;
        }
        catch
        {
            Debug.Log("Button: No text detected");
        }
        if (textRectTransform != null)
        {
            // Adjust the text position to simulate a pressed effect
            originalTextPosition = textRectTransform.anchoredPosition;
        }
    }

    void OnEnable()
    {
        _playSoundChannel = _initConnector.PlaySoundChannel;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (conceptTransform != null)
        {
            // Keep original X position, only offset Y
            conceptTransform.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y + offset);
            _playSoundChannel.RaiseEvent("click_1");
        }

        if (textRectTransform != null)
        {
            // Adjust the text position to simulate a pressed effect
            textRectTransform.anchoredPosition = new Vector2(originalTextPosition.x, originalTextPosition.y + offset);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (conceptTransform != null)
        {
            // Restore the original text position
            conceptTransform.anchoredPosition = originalPosition;
        }
        if (textRectTransform != null)
        {
            // Restore the original text position
            textRectTransform.anchoredPosition = originalTextPosition;
        }
    }
}
