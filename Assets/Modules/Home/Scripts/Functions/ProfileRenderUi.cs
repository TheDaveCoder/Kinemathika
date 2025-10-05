using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;
public class ProfileRenderUi : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text userName;
    [SerializeField] private TMP_Text role;
    [SerializeField] private TMP_Text schoolName;
    [SerializeField] private TMP_Text className;
    [SerializeField] private List<ProgressEntry> progressEntries;
    private Dictionary<string, ProgressPayload> progressMap = new Dictionary<string, ProgressPayload>();
    [SerializeField] private InitConnector _initConnector;
    void Awake()
    {
        progressMap.Clear();
        foreach (var progress in progressEntries)
        {
            // Assuming ButtonPrefab has a string ID field
            if (!progressMap.ContainsKey(progress.Key))
            {
                progressMap.Add(progress.Key, progress.Progress);
            }
            else
            {
                Debug.LogWarning($"Duplicate button prefab id: {progress.Progress}");
            }
        }
    }

    void OnEnable()
    {
        Debug.Log("Rendering Profile..");
        _ = RenderUi();
    }

    private async Task<List<AvailableLevel>> GetAvailableLevels()
    {
        var tcs = new TaskCompletionSource<List<AvailableLevel>>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdAvailableLevelsChannel.RaiseEvent(
            new RequestData<List<AvailableLevel>>(
                "availableLevels",
                availableLevels => tcs.SetResult(availableLevels)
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
                userProgress => tcs.SetResult(userProgress)
            )
        );
        // Wait for the callback to be invoked
        return await tcs.Task;
    }

    private async Task<string> GetUserId()
    {
        var tcs = new TaskCompletionSource<string>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdUserIdChannel.RaiseEvent(
            new RequestData<string>(
                "userId",
                userId => tcs.SetResult(userId)
            )
        );
        // Wait for the callback to be invoked
        return await tcs.Task;
    }

    private async Task RenderUi()
    {
        // Set user name
        userName.text = PlayerPrefs.GetString("sb_name");
        // Set role
        role.text = PlayerPrefs.GetString("sb_role");
        // Set school name
        schoolName.text = PlayerPrefs.GetString("sb_school_name");
        // Set class name
        className.text = PlayerPrefs.GetString("sb_class_name");
        // Set progress
        var userProgresses = await GetUserProgress();
        Debug.Log("Profile UI: User Progress Fetched");
        var availableLevels = await GetAvailableLevels();
        Debug.Log("Profile UI: Available Levels fetched");
        // Map available levels by concept
        var availableLevelsMap = availableLevels
            .GroupBy(level => level.concept_id)
            .ToDictionary(group => group.Key, group => group.Count());
        // Update Progress Bars
        foreach (var progressData in userProgresses)
        {
            var conceptId = progressData.concept_id;
            // Calculate Progress
            // Check if concept is unlocked
            int conceptCompletedCount = 0;
            if (!string.IsNullOrEmpty(progressData.completed_problems))
            {
                conceptCompletedCount = progressData.completed_problems.Split(",").ToList().Count;
            }
            int availableLevelsCount = availableLevelsMap[conceptId];
            Debug.Log($"completed count: {conceptCompletedCount}, available count: {availableLevelsCount}");
            Debug.Log($"divided: {(float) conceptCompletedCount/availableLevelsCount}");
            float progressFloat = (float) conceptCompletedCount / availableLevelsCount;
            // Update bar scale
            Vector3 scale = progressMap[conceptId].ProgressReference.localScale;
            scale.x = progressFloat;
            progressMap[conceptId].ProgressReference.localScale = scale;
            // Update progress text
            progressMap[conceptId].ProgressText.text = $"{conceptCompletedCount}/{availableLevelsCount}";
        }
    }
}