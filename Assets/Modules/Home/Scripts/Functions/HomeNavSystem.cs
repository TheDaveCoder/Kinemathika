using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class HomeNavSystem : MonoBehaviour
{
    [SerializeField] private List<ScreenReferenceEntry> screens;
    [SerializeField] private LocalNavChannelSO _localNavChannel;
    [SerializeField] private float transitionDuration = 0.5f;
    [SerializeField] private AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Dictionary<string, RectTransform> screenMap = new Dictionary<string, RectTransform>();
    private RectTransform currentScreen;

    private void Awake()
    {
        foreach (var entry in screens)
        {
            if (!screenMap.ContainsKey(entry.Key))
                screenMap.Add(entry.Key, entry.ScreenReference);
        }

        // Initial positioning
        foreach (var kvp in screenMap)
        {
            if (kvp.Key == "menu")
            {
                kvp.Value.anchoredPosition = Vector2.zero;
                currentScreen = kvp.Value;
            }
            else if (kvp.Key == "concept_menu")
            {
                kvp.Value.anchoredPosition = new Vector2(Screen.width, 0);
            }
            else if (kvp.Key == "profile")
            {
                kvp.Value.anchoredPosition = new Vector2(-Screen.width, 0);
            }
        }
    }

    private void OnEnable()
    {
        _localNavChannel.OnEventRaised += PerformLocalNavigation;
    }

    private void OnDestroy()
    {
        _localNavChannel.OnEventRaised -= PerformLocalNavigation;
    }

    private void PerformLocalNavigation(string screenKey)
    {
        if (!screenMap.ContainsKey(screenKey))
        {
            Debug.LogWarning($"Screen key {screenKey} does not exist.");
            return;
        }

        RectTransform targetScreen = screenMap[screenKey];
        if (targetScreen == currentScreen) return;

        StartCoroutine(SlideTransition(currentScreen, targetScreen));
        currentScreen = targetScreen;
    }

    private IEnumerator SlideTransition(RectTransform fromPanel, RectTransform toPanel)
    {
        float screenWidth = Screen.width;

        Vector2 fromStart = fromPanel.anchoredPosition;
        float direction = Mathf.Sign(toPanel.anchoredPosition.x - fromPanel.anchoredPosition.x);
        Vector2 toStart = new Vector2(direction * screenWidth, 0);
        Vector2 fromEnd = new Vector2(-direction * screenWidth, 0);
        Vector2 toEnd = Vector2.zero;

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

        fromPanel.anchoredPosition = fromEnd;
        toPanel.anchoredPosition = toEnd;
    }

}
