using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
public class InitializeLevel : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private GameObject NextProcess;
    public AsyncOperationHandle<ProblemInfo> asyncOperationHandle;
    public ProblemInfo problemInfo;

    void Start()
    {
        if (PlayerPrefs.HasKey("problem-id-playing"))
        {
            string problemId = PlayerPrefs.GetString("problem-id-playing");
            Debug.Log($"Loading Problem: {problemId}");
            _ = LoadAsset(problemId);
        }
        else
        {
            Debug.Log("No problems loaded!");
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "No Problems Loaded."));
            _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playmode"));
        }
    }

    private async Task LoadAsset(string problemId)
    {
        string problemFormat = $"Problem/{problemId}";
        asyncOperationHandle = Addressables.LoadAssetAsync<ProblemInfo>(problemFormat);
        await asyncOperationHandle.Task;
        if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Asset loaded successfully!");
            problemInfo = asyncOperationHandle.Result;
            NextProcess.SetActive(true);
        }
        else
        {
            Debug.LogError("Failed to load asset from catalog.");
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Error loading problem."));
            _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playmode"));
        }
    }

    void OnDestroy()
    {
        Addressables.Release(asyncOperationHandle);
    }
}
