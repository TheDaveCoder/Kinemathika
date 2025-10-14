using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class NavigationSystem : MonoBehaviour
{
    [Header("Loading Screen")]
    [SerializeField] private LoadingScreen loadingScreen;
    [Header("Events")]
    [SerializeField] private ResetAppChannelSO resetAppChannel;
    [SerializeField] private NavigateToChannelSO navigateToChannel;
    [SerializeField] private SwitchToChannelSO switchToChannel;
    [SerializeField] private LoadingEndChannelSO loadingEndChannel;
    [Header("Scene Mappings")]
    [SerializeField] private List<SceneReferenceEntry> scenes;

    private Dictionary<string, AssetReference> sceneLookup = new Dictionary<string, AssetReference>();
    private Dictionary<string, AsyncOperationHandle<SceneInstance>> loadedScenes;
    [Header("Event Systems")]
    [SerializeField] private GameObject cameraEventSystem;


    private void Awake()
    {
        loadedScenes = new Dictionary<string, AsyncOperationHandle<SceneInstance>>();
        foreach (var entry in scenes)
        {
            if (!sceneLookup.ContainsKey(entry.key))
                sceneLookup.Add(entry.key, entry.sceneReference);
        }
    }

    private void OnEnable()
    {
        var connector = GetComponentInParent<InitConnector>();
        resetAppChannel = connector.ResetAppChannel;
        navigateToChannel = connector.NavigateToChannel;
        switchToChannel = connector.SwitchToChannel;
        loadingEndChannel = connector.LoadingEndChannel;

        resetAppChannel.OnEventRaised += ResetApp;
        navigateToChannel.OnEventRaised += NavigateTo;
        switchToChannel.OnEventRaised += SwitchTo;
        loadingEndChannel.OnEventRaised += EndLoading;
    }

    public void NavigateTo(string key)
    {
        if (!sceneLookup.ContainsKey(key))
        {
            Debug.LogError($"No scene mapped for key: {key}");
            return;
        }
        loadingScreen.Show();
        StartCoroutine(LoadSceneRoutine(key));
    }

    private void SwitchTo(SwitchPayload payload)
    {
        if (!sceneLookup.ContainsKey(payload.key))
        {
            Debug.LogError($"No scene mapped for key: {payload.key}");
            return;
        }
        if (payload.key == "playmode" && payload.previousKey == "home")
        {
            cameraEventSystem.SetActive(false);

        }
        else if (payload.key == "home" && payload.previousKey == "playmode")
        {
            cameraEventSystem.SetActive(true);
        }
        if (payload.key == "playground" && payload.previousKey == "home")
        {
            cameraEventSystem.SetActive(false);

        }
        else if (payload.key == "home" && payload.previousKey == "playground")
        {
            cameraEventSystem.SetActive(true);
        }
        loadingScreen.Show();
        StartCoroutine(SwitchSceneRoutine(payload));
    }

    private void ResetApp()
    {
        loadingScreen.Show();
        string key = "login";
        StartCoroutine(ResetRoutine(key));
    }

    private void EndLoading()
    {
        Debug.Log("Loading Finished.");
        loadingScreen.Hide();
    }

    private IEnumerator SwitchSceneRoutine(SwitchPayload payload)
    {
        foreach (var hand in loadedScenes.Values)
        {
            Debug.Log("Currently loaded scene: " + hand.Result.Scene.name);
        }
        // Unload previous scene if it was loaded
        if (!string.IsNullOrEmpty(payload.previousKey) && loadedScenes.TryGetValue(payload.previousKey, out var handle))
        {
            Debug.Log("Unloading previous scene: " + payload.previousKey);
            var unloadOp = Addressables.UnloadSceneAsync(handle, true);
            yield return unloadOp;
            loadedScenes.Remove(payload.previousKey);
        }
        // Load the new scene
        yield return LoadSceneRoutine(payload.key);
    }

    private IEnumerator LoadSceneRoutine(string key)
    {
        var loadOp = sceneLookup[key].LoadSceneAsync(LoadSceneMode.Additive, true);
        yield return loadOp;

        if (loadOp.Status == AsyncOperationStatus.Succeeded)
        {
            loadedScenes[key] = loadOp;
            SceneManager.SetActiveScene(loadOp.Result.Scene);
        }
        else
        {
            Debug.LogError($"Failed to load scene with key: {key}");
        }
    }

    public IEnumerator ResetRoutine(string callbackKey)
    {
        var keysToUnload = new List<string>(loadedScenes.Keys);
        foreach (var key in keysToUnload)
        {
            if (key == callbackKey) continue;

            var handle = loadedScenes[key];
            var unloadOp = Addressables.UnloadSceneAsync(handle, true);
            yield return unloadOp;
            loadedScenes.Remove(key);
        }
        // Load the callback key
        yield return LoadSceneRoutine(callbackKey);
    }

}
