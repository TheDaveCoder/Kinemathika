using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Esper.ESave;
using System.Threading.Tasks;
using System.Linq;
using Esper.ESave.Threading;

public class UserDataManager : MonoBehaviour
{
    [SerializeField] private InitConnector initConnector;
    private string userId;
    private SaveState loadedState;

    private void OnEnable()
    {
        // Subscribe to requests
        initConnector.RdUserIdChannel.OnEventRaised += GetUserId;
        initConnector.RdAvailableLevelsChannel.OnEventRaised += GetAvailableLevels;
        initConnector.RdUserProgChannel.OnEventRaised += GetUserProgresses;

        // Start coroutine that waits until ESave is initialized
        StartCoroutine(WaitForESaveInit());
    }

    // Initialization
    // ----------------------------------------------
    private IEnumerator WaitForESaveInit()
    {
        // Wait until ESave reports it's initialized
        while (!ESave.IsInitialized)   // or whatever property ESave uses
        {
            yield return null; // wait a frame
        }

        // Now safe to use ESave
        InitializeUserSave();
    }

    // Save Management
    // ----------------------------------------------
    private async Task LoadCurrentSave(List<SaveState> allSaves, string userId)
    {
        Debug.Log("Loading Saves..");
        foreach (var save in allSaves)
        {
            if (save.HasData("userId"))
            {
                var saveGetOperation = save.GetData<string>("userId");
                await saveGetOperation.task;
                if (saveGetOperation.Result == userId)
                {
                    Debug.Log("User save found");
                    var loadHandle = ESave.Load(save);
                    await loadHandle.task;
                    loadedState = loadHandle.Result;
                    Debug.Log("Active Save State: " + SaveState.active);
                    var op = loadedState.GetData<string>("userId");
                    await op.task;
                    Debug.Log($"Savestate Id: {op.Result}");
                    return;
                }
                else
                {
                    var saveClearOperation = save.GetData<DateTime>("timestamp");
                    await saveClearOperation.task;
                    var saveTimeStamp = saveClearOperation.Result;
                    if ((DateTime.UtcNow - saveTimeStamp).TotalDays > 30)
                    {
                        await ESave.DeleteSave(save).task;
                        Debug.Log("Deleted old save for user: " + saveGetOperation.Result);
                    }
                }
            }
        }
        // No save matched current user, create new one
        Debug.Log("No Save Matches. Creating a new Save..");
        await CreateNewSave(userId);
    }

    private async Task CreateNewSave(string userId)
    {
        var saveCreationOp = ESave.CreateSave();
        await saveCreationOp.task;
        var newSave = saveCreationOp.Result;
        var loadHandle = ESave.Load(newSave);
        await loadHandle.task;
        loadedState = loadHandle.Result;

        var addOperation = loadedState.AddData(
            ("userId", userId),
            ("userProgress", new List<UserProgress>()),
            ("cachedProblems", new List<ProblemSession>()),
            ("availableLevels", new List<AvailableLevel>()),
            ("timestamp", DateTime.UtcNow)
        );

        await addOperation.task;
        await ESave.Save(newSave).task;
        Debug.Log("Created new save for user: " + userId);
        // Navigate("home");
    }

    // Data Access
    // ----------------------------------------------
    private async Task<T> GetData<T>(string dataId)
    {
        var loadHandle = loadedState.GetData<T>(dataId);
        await loadHandle.task;
        Debug.Log("Done loading: " + loadHandle.Result);
        if (loadHandle.state == SaveOperation<T>.State.Failed)
        {
            Debug.Log($"[GetData] Load failed for {dataId}. Result is null or invalid.");
            throw new Exception($"SaveOperation failed for key: {dataId}");
        }
        return loadHandle.Result;
    }

    private async void GetUserId(RequestData<string> requestData)
    {
        try
        {
            var data = await GetData<string>(requestData.key);
            requestData.OnResponse?.Invoke(data);
        }
        catch (Exception ex)
        {
            Debug.Log($"[GetUserId] Failed to load {requestData.key}: {ex.Message}");
        }
    }

    private async void GetAvailableLevels(RequestData<List<AvailableLevel>> requestData)
    {
        try
        {
            var data = await GetData<List<AvailableLevel>>(requestData.key);
            requestData.OnResponse?.Invoke(data);
        }
        catch (Exception ex)
        {
            Debug.Log($"[GetUserId] Failed to load {requestData.key}: {ex.Message}");
        }
    }

    private async void GetUserProgresses(RequestData<List<UserProgress>> requestData)
    {
        try
        {
            var data = await GetData<List<UserProgress>>(requestData.key);
            Debug.Log("TEST IF DATA IS BEING FETCHED SUCCESSFULY");

            try
            {
                requestData.OnResponse?.Invoke(data);
            }
            catch (Exception callbackEx)
            {
                Debug.LogError($"[GetUserProgresses] Callback threw: {callbackEx.Message}\n{callbackEx.StackTrace}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[GetUserProgresses] Failed to load {requestData.key}: {ex.Message}\n{ex.StackTrace}");
        }
    }


    // Utils
    // ----------------------------------------------
    private void Navigate(string screenKey)
    {
        GetComponentInParent<InitConnector>().NavigateToChannel.RaiseEvent(screenKey);
    }

    private async void InitializeUserSave()
    {
        userId = PlayerPrefs.GetString("sb_user_id", null);

        if (string.IsNullOrEmpty(userId))
        {
            Debug.LogWarning("No userId found in PlayerPrefs.");
            GetComponentInParent<InitConnector>()
                .SwitchToChannel
                .RaiseEvent(new SwitchPayload("login", "launcher"));
            return;
        }

        // Load save state
        var op = ESave.GetAllSaveStates();
        await op.task;
        await LoadCurrentSave(op.Result, userId);

        var hasInternet = await InternetConnectionTester.HasInternetAsync();
        if (!hasInternet)
        {
            Debug.Log("No internet connection. Using cached data.");
            GetComponent<ProcessSequence>().Progress();
            return;
        }

        try
        {
            // Validate and refresh authentication
            bool authValid = await ValidateAndRefreshAuth();
            if (!authValid)
            {
                return; // Auth failed, already redirected to login
            }

            // Set class and school names
            await SetAdditionalPrefs();

            // Run sync operations in parallel where possible
            var progressTask = SyncUserProgress();
            var levelsTask = RefreshAvailableLevels();

            await Task.WhenAll(progressTask, levelsTask);

            // Upload cached attempts (sequential after progress sync)
            await UploadCachedAttempts();

            // Save all changes
            await ESave.Save(loadedState).task;
            Debug.Log("All sync operations completed successfully");
            Debug.Log("=========================");

            GetComponent<ProcessSequence>().Progress();
        }
        catch (Exception ex)
        {
            Debug.LogError($"Critical error during user save initialization: {ex.Message}");
            ShowErrorModal("SYNC_ERROR", "Failed to sync user data. Some features may not be available.");
        }
    }

    private async Task<bool> ValidateAndRefreshAuth()
    {
        var accessToken = PlayerPrefs.GetString("sb_access_token");
        var sbClient = new SupabaseAuth();

        bool isValid = await sbClient.ValidateTokenAsync(accessToken);
        if (isValid)
        {
            return true;
        }

        Debug.Log("Access token invalid, attempting refresh...");
        var refreshToken = PlayerPrefs.GetString("sb_refresh_token");
        var authResult = await sbClient.RefreshTokenAsync(refreshToken);

        if (authResult.Success)
        {
            sbClient.UpdateCachedSession(authResult);
            userId = PlayerPrefs.GetString("sb_user_id", null);
            Debug.Log("Token refreshed successfully");
            return true;
        }
        else
        {
            Debug.Log("Refresh token expired! Redirecting to login.");
            GetComponentInParent<InitConnector>()
                .SwitchToChannel
                .RaiseEvent(new SwitchPayload("login", "launcher"));
            return false;
        }
    }

    private async Task SetAdditionalPrefs()
    {
        string role = PlayerPrefs.GetString("sb_role");
        string schoolId = PlayerPrefs.GetString("sb_school_id");
        var accessToken = PlayerPrefs.GetString("sb_access_token");
        var sDbClient = new SupabaseDb();

        Debug.Log("Attempting School Fetch");
        var schoolInfo = (await sDbClient.SupabaseGetAsync<List<SchoolInfo>>(
            "school",
            accessToken,
            "organization",
            $"?school_id=eq.{schoolId}"
        ))[0];
        Debug.Log("School Fetch successful");
        PlayerPrefs.SetString("sb_school_name", schoolInfo.school_name);
        if (role == "student")
        {
            string classId = PlayerPrefs.GetString("sb_class_id");
            Debug.Log("Attempting Class Fetch");
            var classInfo = (await sDbClient.SupabaseGetAsync<List<ClassInfo>>(
                "class",
                accessToken,
                "organization",
                $"?class_id=eq.{classId}"
            ))[0];
            Debug.Log("Class Fetch successful");
            PlayerPrefs.SetString("sb_class_name", classInfo.class_name);
        }
        else
        {
            PlayerPrefs.SetString("sb_class_name", "N/A");
        }
    }

    private async Task SyncUserProgress()
    {
        var sDbClient = new SupabaseDb();
        var accessToken = PlayerPrefs.GetString("sb_access_token");

        try
        {
            // Fetch online progress
            var onlineProgress = await sDbClient.SupabaseGetAsync<List<UserProgress>>(
                "userprogress",
                accessToken,
                "analytics"
            );

            // Load cached progress
            var userProgLoadOp = loadedState.GetData<List<UserProgress>>("userProgress");
            await userProgLoadOp.task;
            var cachedProgress = userProgLoadOp.Result ?? new List<UserProgress>();

            // Merge progress data
            var finalProgress = MergeProgressData(cachedProgress, onlineProgress);

            // Update local cache
            var addOp = loadedState.AddData(("userProgress", finalProgress));
            await addOp.task;

            // Update server with individual PATCH requests
            await UpdateProgressOnServer(finalProgress);

            // Set current concept
            string currentConcept = "";
            foreach (var progress in onlineProgress)
            {
                List<string> completedProblems = progress.completed_problems.Split(", ").ToList();
                if (completedProblems.Count != 12 || completedProblems.Count != 15)
                {
                    currentConcept = progress.concept_id;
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

            Debug.Log($"Progress sync completed: {finalProgress.Count} entries processed.");
            Debug.Log($"Current concept: {PlayerPrefs.GetString("current-concept")}");
        }
        catch (SupabaseDbException ex)
        {
            Debug.LogError($"Progress sync failed: {ex.Error.code} - {ex.Error.message}");
            ShowErrorModal(ex.Error.code, ex.Error.message);
            throw; // Re-throw to be caught by main try-catch
        }
    }

    private List<UserProgress> MergeProgressData(List<UserProgress> cached, List<UserProgress> online)
    {
        var merged = new Dictionary<string, UserProgress>();

        // Start with cached progress
        foreach (var c in cached)
        {
            merged[c.concept_id] = c;
        }

        // Merge with online progress (newer timestamps win)
        foreach (var o in online)
        {
            if (merged.TryGetValue(o.concept_id, out var existing))
            {
                if (o.last_updated > existing.last_updated)
                {
                    merged[o.concept_id] = o;
                }
            }
            else
            {
                merged[o.concept_id] = o;
            }
        }

        return merged.Values.ToList();
    }

    private async Task UploadCachedAttempts()
    {
        var sDbClient = new SupabaseDb();
        var accessToken = PlayerPrefs.GetString("sb_access_token");

        try
        {
            var cachedAttemptsLoadOp = loadedState.GetData<List<ProblemSession>>("cachedProblems");
            await cachedAttemptsLoadOp.task;
            var cachedAttempts = cachedAttemptsLoadOp.Result ?? new List<ProblemSession>();

            if (cachedAttempts.Count == 0)
            {
                Debug.Log("No cached attempts to upload.");
                return;
            }

            // Upload cached attempts to correct endpoint
            var inserted = await sDbClient.SupabasePostAsync<List<ProblemSession>, List<ProblemSession>>(
                "problemattempt", // Fixed: was "userprogress"
                cachedAttempts,
                accessToken,
                "analytics"
            );

            Debug.Log($"Successfully uploaded {inserted?.Count ?? cachedAttempts.Count} cached attempts.");

            // Clear cached attempts
            await ClearCachedAttempts();
        }
        catch (SupabaseDbException ex)
        {
            Debug.LogError($"Failed to upload cached attempts: {ex.Error.code} - {ex.Error.message}");
            // Don't throw - we can continue without uploading attempts
        }
    }

    private async Task ClearCachedAttempts()
    {
        try
        {
            var delDataOp = loadedState.DeleteData("cachedProblems");
            await delDataOp.task;

            if (delDataOp.Result)
            {
                var freshContainer = new List<ProblemSession>();
                var freshContainerOp = loadedState.AddData("cachedProblems", freshContainer);
                await freshContainerOp.task;
                Debug.Log("Cached attempts cleared successfully.");
            }
            else
            {
                Debug.LogWarning("Failed to delete cached problems data.");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error clearing cached attempts: {ex.Message}");
        }
    }

    private async Task RefreshAvailableLevels()
    {
        var sDbClient = new SupabaseDb();
        var accessToken = PlayerPrefs.GetString("sb_access_token");

        try
        {
            var availableLevels = await sDbClient.SupabaseGetAsync<List<AvailableLevel>>(
                "problem",
                accessToken,
                "learning_content"
            );

            // Only update if we got data
            if (availableLevels != null && availableLevels.Count > 0)
            {
                // Remove old levels if they exist
                if (loadedState.HasData("availableLevels"))
                {
                    var deleteCachedLevelsOp = loadedState.DeleteData("availableLevels");
                    await deleteCachedLevelsOp.task;
                }

                // Add new levels
                var newLevelsOp = loadedState.AddData("availableLevels", availableLevels);
                await newLevelsOp.task;

                Debug.Log($"Available levels updated: {availableLevels.Count} levels cached.");
            }
            else
            {
                Debug.LogWarning("No available levels received from server.");
            }
        }
        catch (SupabaseDbException ex)
        {
            Debug.LogError($"Failed to fetch available levels: {ex.Error.code} - {ex.Error.message}");
            // Don't throw - we can continue with cached levels
        }
    }

    private void ShowErrorModal(string code, string message)
    {
        GetComponentInParent<InitConnector>()
            .ModalOpenChannel
            .RaiseEvent(new ModalPayload("modal_def", code, message));
    }

    private async Task UpdateProgressOnServer(List<UserProgress> progressList)
    {
        var sDbClient = new SupabaseDb();
        var accessToken = PlayerPrefs.GetString("sb_access_token");

        foreach (var progress in progressList)
        {
            try
            {
                await sDbClient.SupabasePatchAsync(
                    "userprogress",
                    new { completed_problems = progress.completed_problems, last_updated = progress.last_updated },
                    $"?user_id=eq.{userId}&concept_id=eq.{progress.concept_id}",
                    accessToken,
                    "analytics"
                );
            }
            catch (SupabaseDbException ex)
            {
                Debug.LogError($"Failed to update progress for concept {progress.concept_id}: {ex.Error.message}");
                // Continue with other progress items even if one fails
            }
        }

        Debug.Log($"Progress server update completed for {progressList.Count} items.");
    }
}
