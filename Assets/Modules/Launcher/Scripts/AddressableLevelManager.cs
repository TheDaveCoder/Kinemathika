using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Linq;
using UnityEngine.ResourceManagement.AsyncOperations;
public class AddressableLevelManager : MonoBehaviour
{
    [SerializeField] private List<RemoteCatalog> RemoteCatalogPaths;
    [SerializeField] private List<RemoteCatalog> RemoteCatalogPathsAndroid;
    [SerializeField] private List<RemoteCatalog> RemoteCatalogPathsIos;
    [SerializeField] private InitConnector initConnector;
    private int _loadedCatalogs;
    void Start()
    {
        initConnector.AmDownloadConceptChannel.OnEventRaised += InitializeLevels;
        _ = LevelManagerInitializer();
    }

    private async Task LevelManagerInitializer()
    {
        await LoadRemoteCatalogs();
        string currentConcept = PlayerPrefs.GetString("current-concept");
        await CheckDownloadedLevels(currentConcept);
        initConnector.NavigateToChannel.RaiseEvent("home");
    }

    private async Task LoadRemoteCatalogs()
    {
        try
        {
            List<RemoteCatalog> chosenCatalog = null;
            chosenCatalog = RemoteCatalogPathsAndroid;
            // Load Catalogs
            foreach (var path in chosenCatalog)
            {
                var tempHandle = Addressables.LoadContentCatalogAsync(path.CatalogPath, true);
                await tempHandle.Task;
                Debug.Log($"Catalog Loaded: {path.CatalogPath}");
                _loadedCatalogs++;
            }
            if (_loadedCatalogs == chosenCatalog.Count)
            {
                Debug.Log("All catalogs loaded successfully.");
                PlayerPrefs.SetInt("playmode-available", 1);
                PlayerPrefs.Save();
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Exception while loading catalogs: " + ex.Message);
            initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_def", "Error", $"Exception while loading catalogs:{ex.Message}.\nPlease try again."));
            initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("login", "launcher"));
        }
    }

    private async Task CheckDownloadedLevels(string conceptId)
    {
        var availableLevels = await GetCachedLevels();
        // Filter available levels by concept id
        var filteredLevels = availableLevels.Where(level => level.concept_id.Equals(conceptId)).ToList();
        foreach (var level in filteredLevels)
        {
            string address = $"Problem/{level.problem_id}";
            var checkDownloadOp = Addressables.GetDownloadSizeAsync(address);
            await checkDownloadOp.Task;
            if (checkDownloadOp.Status == AsyncOperationStatus.Succeeded)
            {
                if (checkDownloadOp.Result > 0)
                {
                    // Asset not downloaded, downloading
                    var hasInternet = await InternetConnectionTester.HasInternetAsync();
                    if (hasInternet)
                    {
                        var downloadHandle = Addressables.DownloadDependenciesAsync(address);
                        await downloadHandle.Task;

                        if (downloadHandle.Status == AsyncOperationStatus.Succeeded)
                        {
                            Debug.Log($"Downloaded asset for level {level.problem_id}");
                        }
                        else
                        {
                            Debug.LogWarning($"Failed to download asset for level {level.problem_id}");
                        }

                        Addressables.Release(downloadHandle);
                    }
                }
                else
                {
                    Debug.Log($"Asset for level {level.problem_id} already downloaded");
                }
            }
            else
            {
                Debug.LogWarning($"Failed to check download size for {address}");
            }
            Addressables.Release(checkDownloadOp);
        }
    }

    private async Task<List<AvailableLevel>> GetCachedLevels()
    {
        TaskCompletionSource<List<AvailableLevel>> tcs = new TaskCompletionSource<List<AvailableLevel>>();
        initConnector.RdAvailableLevelsChannel.RaiseEvent(new RequestData<List<AvailableLevel>>("availableLevels", (response) =>
        {
            tcs.TrySetResult(response);
        }));

        return await tcs.Task;
    }

    // Event Handlers
    private async void InitializeLevels(DownloadNewConceptPl downloadNewConceptPl)
    {
        await CheckDownloadedLevels(downloadNewConceptPl.NewConceptId);
        downloadNewConceptPl.OnResponse.Invoke();
    }
}
