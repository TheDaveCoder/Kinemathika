using UnityEngine;
using TMPro;

public class ModalPopup : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private GameObject overlay;
    private RectTransform rectTransform;
    private Vector2 targetPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetPosition = rectTransform.anchoredPosition; // the "center" position
    }

    public void SetValues(string title, string message)
    {
        titleText.text = title;
        messageText.text = message;
    }

    public void Show()
    {
        overlay.SetActive(true);
        rectTransform.anchoredPosition = targetPosition;
    }

    public void Hide()
    {
        overlay.SetActive(false);
        gameObject.SetActive(false);
    }
}
