using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using System.Linq;
using Unity.VisualScripting;

public class ConceptSwitcher : MonoBehaviour
{
    [SerializeField] InitConnector _initConnector;
    [SerializeField] GameObject _menuGO;
    [SerializeField] string RepresentingConcept = "";
    public async void SwitchConcepts()
    {
        string currentConcept = PlayerPrefs.GetString("current-concept");
        Debug.Log($"Current Concept: {currentConcept}");
        // Check if concept reverse switching
        bool isReverseSwitching = string.Compare(currentConcept, RepresentingConcept, StringComparison.Ordinal) > 0;
        // Check if concept is unlocked
        bool isUnlocked = false;
        if (isReverseSwitching)
        {
            isUnlocked = true;
        }
        else
        {
            var userProgresses = await GetUserProgress();
            var availableConcepts = await GetAvailableLevelsAsync();
            var currentUserProgress = userProgresses.Find(progress => progress.concept_id == currentConcept);
            List<List<AvailableLevel>> availableLevels = availableConcepts
            .GroupBy(lvl => lvl.concept_id)
            .Select(g => g.ToList())
            .ToList();
            List<AvailableLevel> availableLevelsForConcept = availableLevels.Find(levelGroup => levelGroup[0].concept_id == currentConcept);
            int completedCount = 0;
            if (!string.IsNullOrEmpty(currentUserProgress.completed_problems))
            {
                completedCount = currentUserProgress.completed_problems.Split(",").ToList().Count;
                Debug.Log($"Completed count is: {completedCount} for concept {currentConcept}");
            }
            isUnlocked = completedCount == availableLevelsForConcept.Count;
        }
        // Check if switching
        if (!string.IsNullOrEmpty(RepresentingConcept) && RepresentingConcept != currentConcept)
        {
            if (isUnlocked)
            {
                await Switch();
                return;
            }
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_def", "Locked", "Concept is still locked."));
            return;
        }
        // No switch
        GetComponent<LocalNav>().Navigate();
        return;
    }

    private async Task Switch()
    {
        PlayerPrefs.SetString("current-concept", RepresentingConcept);
        _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_busy", "Loading", "Fetching Levels.."));
        await DownloadConcept(RepresentingConcept);
        Debug.Log("Local Nav: Refreshing UI");
        _menuGO.SetActive(false);
        _menuGO.SetActive(true);

        var uiRenderer = _menuGO.GetComponent<MainmenuRenderUi>();
        await uiRenderer.RefreshCompleted;
        Debug.Log("Local Nav: Refresh Done");
        GetComponent<LocalNav>().Navigate();
    }

    private async Task<List<UserProgress>> GetUserProgress()
    {
        var tcs = new TaskCompletionSource<List<UserProgress>>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdUserProgChannel.RaiseEvent(
            new RequestData<List<UserProgress>>(
                "userProgress",
                userProgress => tcs.SetResult(userProgress)
            )
        );

        // Wait for the callback to be invoked
        return await tcs.Task;
    }

    private async Task<List<AvailableLevel>> GetAvailableLevelsAsync()
    {
        var tcs = new TaskCompletionSource<List<AvailableLevel>>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdAvailableLevelsChannel.RaiseEvent(
            new RequestData<List<AvailableLevel>>(
                "availableLevels",
                availableLevels => tcs.TrySetResult(availableLevels)
            )
        );

        // Wait for the callback to be invoked
        return await tcs.Task;
    }

    private async Task DownloadConcept(string conceptId)
    {
        Debug.Log("Downloading new concept");
        var tcs = new TaskCompletionSource<bool>();
        GetComponentInParent<InitConnector>().AmDownloadConceptChannel.RaiseEvent(
            new DownloadNewConceptPl(
                conceptId,
                () => tcs.SetResult(true)
            )
        );
        await tcs.Task;
    }
}
