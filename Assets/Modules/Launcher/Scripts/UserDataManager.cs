using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using Esper.ESave;
using System.Threading.Tasks;
using System.Linq;
using Esper.ESave.Threading;
using Unity.VisualScripting;

public class UserDataManager : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    private string _userId;
    private SaveState _loadedState;

    private void OnEnable()
    {
        // Subscribe to requests
        _initConnector.RdUserIdChannel.OnEventRaised += GetUserId;
        _initConnector.RdAvailableLevelsChannel.OnEventRaised += GetAvailableLevels;
        _initConnector.RdUserProgChannel.OnEventRaised += GetUserProgresses;
        _initConnector.RequestSaveChannel.OnEventRaised += SaveAttempt;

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
                    _loadedState = loadHandle.Result;
                    Debug.Log("Active Save State: " + SaveState.active);
                    var op = _loadedState.GetData<string>("userId");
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
        _loadedState = loadHandle.Result;

        var addOperation = _loadedState.AddData(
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
        var loadHandle = _loadedState.GetData<T>(dataId);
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

    private async void SaveAttempt(SaveAttemptPl saveAttemptPl)
    {
        await SaveUserAttempt(saveAttemptPl.UserAttempt);
        await SaveUserProgress(saveAttemptPl.ConceptId, saveAttemptPl.ProblemId);
        await ESave.Save(_loadedState).task;
        saveAttemptPl.OnResponse?.Invoke();
    }

    private async Task SaveUserAttempt(ProblemSession newProblemSession)
    {
        // Update save attempt
        var userAttempts = await GetData<List<ProblemSession>>("cachedProblems");
        userAttempts.Add(newProblemSession);
        var updateAttemptsOp = _loadedState.AddData(("cachedProblems", userAttempts));
        await updateAttemptsOp.task;
        // Update timestamp
        var updateTsOp = _loadedState.AddData(("timestamp", DateTime.UtcNow));
        await updateTsOp.task;
        // Attempt upload
        bool online = await InternetConnectionTester.HasInternetAsync();
        if (online)
            _ = UploadCachedAttempts();
    }

    private async Task SaveUserProgress(string conceptId, string problemId)
    {
        // Modify user progress
        Debug.Log("User Data Manager: Attempting to save user progress...");
        var userProgresses = await GetData<List<UserProgress>>("userProgress");
        var currentUserProg = userProgresses.Find(p => p.concept_id == conceptId);
        if (currentUserProg != null)
        {
            var completedProblems = new List<string>();
            if (!string.IsNullOrEmpty(currentUserProg.completed_problems))
            {
                completedProblems = currentUserProg.completed_problems.Split(", ").ToList();
            }
            // Check if problemId already exists to avoid duplicates
            if (!completedProblems.Contains(problemId))
            {
                completedProblems.Add(problemId);
                Debug.Log("User Data Manager: New problem completed: " + string.Join(", ", completedProblems));
                currentUserProg.completed_problems = string.Join(", ", completedProblems);
                currentUserProg.last_updated = DateTime.UtcNow;
            }
        }
        // replace current user progress in userProgresses with currentUserProg
        int index = userProgresses.FindIndex(p => p.concept_id == conceptId);
        if (index != -1)
        {
            Debug.Log("User Data Manager: Replacing saved user progress for given concept...");
            userProgresses[index] = currentUserProg;
        }
        // Update user progress
        Debug.Log("User Data Manager: Saving changes to user progress...");
        var updateProgOp = _loadedState.AddData(("userProgress", userProgresses));
        await updateProgOp.task;
        // Update timestamp
        var updateTsOp = _loadedState.AddData(("timestamp", DateTime.UtcNow));
        await updateTsOp.task;
        // Attempt upload
        bool online = await InternetConnectionTester.HasInternetAsync();
        if (online)
            _ = SyncUserProgress();
    }


    // Utils
    // ----------------------------------------------
    private void Navigate(string screenKey)
    {
        GetComponentInParent<InitConnector>().NavigateToChannel.RaiseEvent(screenKey);
    }

    private async void InitializeUserSave()
    {
        _userId = PlayerPrefs.GetString("sb_user_id", null);

        if (string.IsNullOrEmpty(_userId))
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
        await LoadCurrentSave(op.Result, _userId);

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
            await RefreshAvailableLevels();
            await SyncUserProgress();

            // Upload cached attempts (sequential after progress sync)
            await UploadCachedAttempts();

            // Save all changes
            await ESave.Save(_loadedState).task;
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
            _userId = PlayerPrefs.GetString("sb_user_id", null);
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
            // 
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
            PlayerPrefs.SetString("sb_teacher_in_charge_id", classInfo.teacher_in_charge_id);
        }
        else
        {
            PlayerPrefs.SetString("sb_class_name", "N/A");
            PlayerPrefs.SetString("sb_teacher_in_charge_id", "N/A");
        }
        PlayerPrefs.Save();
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

            Debug.Log("Debug!!!! " + onlineProgress[0].last_updated);
            // Load cached progress
            var userProgLoadOp = _loadedState.GetData<List<UserProgress>>("userProgress");
            await userProgLoadOp.task;
            var cachedProgress = userProgLoadOp.Result ?? new List<UserProgress>();
            foreach (var prog in cachedProgress)
            {
                Debug.Log($" - Concept: {prog.concept_id}, Completed: {prog.completed_problems}, Last Updated: {prog.last_updated}");
            }

            // Load available levels for concept completion checks
            var availLevelsLoadOp = _loadedState.GetData<List<AvailableLevel>>("availableLevels");
            await availLevelsLoadOp.task;
            List<List<AvailableLevel>> availableConcepts = availLevelsLoadOp.Result
                .GroupBy(lvl => lvl.concept_id)
                .Select(g => g.ToList())
                .ToList();

            // Merge progress data
            var finalProgress = MergeProgressData(cachedProgress, onlineProgress);
            foreach (var prog in finalProgress)
            {
                Debug.Log($" - Concept: {prog.concept_id}, Completed: {prog.completed_problems}, Last Updated: {prog.last_updated}");
            }

            // Update local cache
            var addOp = _loadedState.AddData(("userProgress", finalProgress));
            await addOp.task;

            // Update server with individual PATCH requests
            await UpdateProgressOnServer(finalProgress);

            // Set current concept
            string currentConcept = "";
            foreach (var progress in onlineProgress)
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

        Debug.Log($"Starting merge with {cached?.Count ?? 0} cached and {online?.Count ?? 0} online entries");

        // Start with cached progress
        if (cached != null)
        {
            foreach (var c in cached)
            {
                Debug.Log($"Adding cached progress for concept {c.concept_id} with {c.completed_problems} completed problems");
                merged[c.concept_id] = c;
            }
        }

        // Merge with online progress (newer timestamps win)
        if (online != null)
        {
            foreach (var o in online)
            {
                if (merged.TryGetValue(o.concept_id, out var existing))
                {
                    Debug.Log($"Found existing progress for {o.concept_id}:");
                    Debug.Log($" - Cached: {existing.completed_problems} (Updated: {existing.last_updated})");
                    Debug.Log($" - Online: {o.completed_problems} (Updated: {o.last_updated})");

                    var onlineTimeUtc = o.last_updated;
                    var existingTimeUtc = existing.last_updated;

                    Debug.Log($"Comparing UTC times for {o.concept_id}:");
                    Debug.Log($" - Online (UTC): {onlineTimeUtc}");
                    Debug.Log($" - Local converted to UTC: {existingTimeUtc}");

                    if (onlineTimeUtc > existingTimeUtc)
                    {
                        Debug.Log($"Using online version for {o.concept_id} as it's newer");
                        merged[o.concept_id] = o;
                    }
                }
                else
                {
                    Debug.Log($"Adding new online progress for concept {o.concept_id} with {o.completed_problems} completed problems at {o.last_updated}");
                    merged[o.concept_id] = o;
                }
            }
        }
        var result = merged.Values.ToList();
        Debug.Log($"Merge completed. Final result has {result.Count} entries");
        return result;
    }

    private async Task UploadCachedAttempts()
    {
        var sDbClient = new SupabaseDb();
        var accessToken = PlayerPrefs.GetString("sb_access_token");

        try
        {
            var cachedAttemptsLoadOp = _loadedState.GetData<List<ProblemSession>>("cachedProblems");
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
            var delDataOp = _loadedState.DeleteData("cachedProblems");
            await delDataOp.task;

            if (delDataOp.Result)
            {
                var freshContainer = new List<ProblemSession>();
                var freshContainerOp = _loadedState.AddData("cachedProblems", freshContainer);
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
                if (_loadedState.HasData("availableLevels"))
                {
                    var deleteCachedLevelsOp = _loadedState.DeleteData("availableLevels");
                    await deleteCachedLevelsOp.task;
                }

                // Add new levels
                var newLevelsOp = _loadedState.AddData("availableLevels", availableLevels);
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
                    $"?user_id=eq.{_userId}&concept_id=eq.{progress.concept_id}",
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
