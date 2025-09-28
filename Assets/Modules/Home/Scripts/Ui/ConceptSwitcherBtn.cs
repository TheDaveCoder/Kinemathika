using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class ConceptSwitcherBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Init Connector")]
    public InitConnector _initConnector;
    [SerializeField] private GameObject conceptImageGO;
    [SerializeField] private int offset = -2;
    private PlaySoundChannelSO _playSoundChannel;
    private Vector2 originalPosition;
    private RectTransform conceptTransform;

    void Start()
    {
        if (conceptImageGO != null)
        {
            // Adjust the image position to simulate a pressed effect
            conceptTransform = conceptImageGO.GetComponent<RectTransform>();
            originalPosition = conceptTransform.anchoredPosition;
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
            // Adjust the text position to simulate a pressed effect
            conceptTransform.anchoredPosition = new Vector2(0, offset);
            // raise click sound in event system
            _playSoundChannel.RaiseEvent("click_1");
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (conceptTransform != null)
        {
            // Restore the original text position
            conceptTransform.anchoredPosition = originalPosition;
        }
    }
}
