using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
public class PlaygroundAssetHandle : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private GameObject NextProcess;
    public AsyncOperationHandle<GameObject> asyncOperationHandle;
    public GameObject PlaygroundModel { get; private set; }
    private string _pgProblemId;

    void OnEnable()
    {
        if (PlayerPrefs.HasKey("playground-id-playing"))
        {
            _pgProblemId = PlayerPrefs.GetString("playground-id-playing");
            Debug.Log($"Playground Asset Handle: Loading Playground: {_pgProblemId}");
            _ = LoadAsset();
        }
        else
        {
            Debug.Log("Playground Asset Handle: No models loaded!");
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Playground Unavailable."));
            _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playground"));
        }
    }

    private async Task LoadAsset()
    {
        try
        {
            // Check if there's a previous handle that needs to be released
            if (asyncOperationHandle.IsValid())
            {
                Addressables.Release(asyncOperationHandle);
            }

            asyncOperationHandle = Addressables.LoadAssetAsync<GameObject>(_pgProblemId);

            // Check if the operation started successfully
            if (!asyncOperationHandle.IsValid())
            {
                throw new Exception("Playground Asset Handle: Failed to start asset loading operation");
            }

            await asyncOperationHandle.Task;

            if (asyncOperationHandle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log("Playground Asset Handle: Asset loaded successfully!");
                PlaygroundModel = asyncOperationHandle.Result;
                NextProcess.SetActive(true);
            }
            else
            {
                throw new Exception($"Playground Asset Handle: Asset loading failed with status - {asyncOperationHandle.Status}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Playground Asset Handle: Failed to load asset from catalog. Error: {e.Message}");
            PlayerPrefs.SetString("playground-id-playing", "");
            PlayerPrefs.Save();
            _initConnector.SwitchToChannel.RaiseEvent(
                new SwitchPayload("home", "playground")
            );
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "error", "Error loading playground model."));
            return;
        }
    }

    void OnDestroy()
    {
        Addressables.Release(asyncOperationHandle);
    }
}
