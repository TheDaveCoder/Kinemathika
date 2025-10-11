using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Linq;
using System;
using System.Threading.Tasks;
using UnityEngine.UI;
using Unity.VisualScripting;
public class ConceptInitializer : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private GameObject _container;


    void Awake()
    {
        _ = InitializeCurrentConcept();
    }

    async Task InitializeCurrentConcept()
    {
        // Set Current Concept
        List<AvailableLevel> availableLevels = await GetAvailableLevelsAsync();
        List<UserProgress> userProgresses = await GetUserProgress();
        List<List<AvailableLevel>> availableConcepts = availableLevels
            .GroupBy(lvl => lvl.concept_id)
            .Select(g => g.ToList())
            .ToList();
        string currentConcept = "";
        foreach (var progress in userProgresses)
        {
            var currentConceptLevelCount = availableConcepts.Find(c => c[0].concept_id == progress.concept_id)?.Count;
            List<string> completedProblems = progress.completed_problems.Split(", ").ToList();
            if (completedProblems.Count != currentConceptLevelCount)
            {
                currentConcept = progress.concept_id;
                Debug.Log($"Concept {progress.concept_id} is incomplete. at {currentConceptLevelCount} and {completedProblems.Count}");
                break;
            }
        }
        if (string.IsNullOrEmpty(currentConcept))
        {
            PlayerPrefs.SetString("current-concept", "C101");
        }
        else
        {
            PlayerPrefs.SetString("current-concept", currentConcept);
        }
        PlayerPrefs.Save();

        // Continue
        _container.SetActive(true);
        Destroy(this.gameObject);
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

    private async Task<List<UserProgress>> GetUserProgress()
    {
        var tcs = new TaskCompletionSource<List<UserProgress>>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdUserProgChannel.RaiseEvent(
            new RequestData<List<UserProgress>>(
                "userProgress",
                userProgress => tcs.TrySetResult(userProgress)
            )
        );

        // Wait for the callback to be invoked
        return await tcs.Task;
    }
}