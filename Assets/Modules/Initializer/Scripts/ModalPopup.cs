using UnityEngine;
using TMPro;
using System;

public class ModalPopup : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private GameObject overlay;
    private Action onAction;
    private RectTransform rectTransform;
    private Vector2 targetPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        targetPosition = rectTransform.anchoredPosition; // the "center" position
    }

    public void SetValues(string title, string message, Action onAction = null)
    {
        titleText.text = title;
        messageText.text = message;
        this.onAction = onAction;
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

    public void HandleAction()
    {
        onAction?.Invoke();
        Hide();
    }
}
