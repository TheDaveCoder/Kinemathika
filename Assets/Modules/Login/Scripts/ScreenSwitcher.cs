using UnityEngine;
using System.Collections;

public class ScreenSwitcher : MonoBehaviour
{
    [SerializeField] private RectTransform loginPanel;
    [SerializeField] private RectTransform passwordResetPanel;
    [SerializeField] private float transitionDuration = 0.5f;
    [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private bool isPasswordReset = false;
    private bool isTransitioning = false;

    private void Start()
    {
        // Ensure both panels are active but positioned correctly
        loginPanel.gameObject.SetActive(true);
        passwordResetPanel.gameObject.SetActive(true);

        // Set initial positions - password reset panel starts on the left
        loginPanel.anchoredPosition = Vector2.zero;
        passwordResetPanel.anchoredPosition = new Vector2(-Screen.width, 0);
    }

    public void OnSwitchButtonClick()
    {
        if (isTransitioning) return;

        isPasswordReset = !isPasswordReset;
        RectTransform fromPanel = isPasswordReset ? loginPanel : passwordResetPanel;
        RectTransform toPanel = isPasswordReset ? passwordResetPanel : loginPanel;

        StartCoroutine(SlideTransition(fromPanel, toPanel));
    }

    private IEnumerator SlideTransition(RectTransform fromPanel, RectTransform toPanel)
    {
        isTransitioning = true;

        float slideDistance = Screen.width;

        Vector2 fromStart = fromPanel.anchoredPosition;
        Vector2 fromEnd = isPasswordReset ? new Vector2(slideDistance, 0) : new Vector2(-slideDistance, 0);
        Vector2 toStart = isPasswordReset ? new Vector2(-slideDistance, 0) : new Vector2(slideDistance, 0);
        Vector2 toEnd = Vector2.zero;

        // Set starting position for incoming panel
        toPanel.anchoredPosition = toStart;

        float elapsed = 0f;
        while (elapsed < transitionDuration)
        {
            float t = elapsed / transitionDuration;
            float curveValue = transitionCurve.Evaluate(t);

            fromPanel.anchoredPosition = Vector2.Lerp(fromStart, fromEnd, curveValue);
            toPanel.anchoredPosition = Vector2.Lerp(toStart, toEnd, curveValue);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Set final positions
        fromPanel.anchoredPosition = fromEnd;
        toPanel.anchoredPosition = toEnd;

        isTransitioning = false;
    }
}