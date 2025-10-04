using System.Threading.Tasks;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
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
        asyncOperationHandle = Addressables.LoadAssetAsync<ProblemInfo>(problemFormat);
        await asyncOperationHandle.Task;
        if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Level Asset Handle: Asset loaded successfully!");
            LevelProblemInfo = asyncOperationHandle.Result;
            NextProcess.SetActive(true);
        }
        else
        {
            Debug.LogError("Level Asset Handle: Failed to load asset from catalog.");
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Error loading problem."));
            _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playmode"));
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
