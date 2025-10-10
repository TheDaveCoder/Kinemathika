using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
public class LevelAssetHandle : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private GameObject NextProcess;
    public AsyncOperationHandle<ProblemInfo> asyncOperationHandle;
    public ProblemInfo LevelProblemInfo { get; private set; }
    private string _levelProblemId;

    void OnEnable()
    {
        if (PlayerPrefs.HasKey("problem-id-playing"))
        {
            _levelProblemId = PlayerPrefs.GetString("problem-id-playing");
            Debug.Log($"Level Asset Handle: Loading Problem: {_levelProblemId}");
            _ = LoadAsset();
        }
        else
        {
            Debug.Log("Level Asset Handle: No problems loaded!");
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Problem Unavailable."));
            _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playmode"));
        }
    }

    private async Task LoadAsset()
    {
        string problemFormat = $"Problem/{_levelProblemId}";
        try
        {
            // Check if there's a previous handle that needs to be released
            if (asyncOperationHandle.IsValid())
            {
                Addressables.Release(asyncOperationHandle);
            }

            asyncOperationHandle = Addressables.LoadAssetAsync<ProblemInfo>(problemFormat);

            // Check if the operation started successfully
            if (!asyncOperationHandle.IsValid())
            {
                throw new Exception("Failed to start asset loading operation");
            }

            await asyncOperationHandle.Task;

            if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log("Level Asset Handle: Asset loaded successfully!");
                LevelProblemInfo = asyncOperationHandle.Result;
                NextProcess.SetActive(true);
            }
            else
            {
                throw new Exception($"Asset loading failed with status: {asyncOperationHandle.Status}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Level Asset Handle: Failed to load asset from catalog. Error: {e.Message}");
            PlayerPrefs.SetString("current_problem_id", "");
            PlayerPrefs.Save();
            _initConnector.SwitchToChannel.RaiseEvent(
                new SwitchPayload("home", "playmode")
            );
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Error loading problem."));
            return;
        }
    }

    void OnDestroy()
    {
        Addressables.Release(asyncOperationHandle);
        // Unload simulation environment
        // UnityEngine.SceneManagement.Scene simulatedScene = SceneManager.GetSceneByName("SimulatedEnvironment");
        // if (simulatedScene.IsValid() && simulatedScene.isLoaded)
        // {
        //     SceneManager.UnloadSceneAsync("SimulatedEnvironment");
        // }
    }
}
