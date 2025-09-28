using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
public class SampleCatalogInitializer : MonoBehaviour
{
    [SerializeField] private List<RemoteCatalog> RemoteCatalogPaths;
    [SerializeField] private string SampleProblemId;
    [SerializeField] private GameObject NextProcess;
    void Start()
    {
        _ = RemoteCatalogInitializer();
    }

    private async Task RemoteCatalogInitializer()
    {
        try
        {
            // Load Catalogs
            foreach (var path in RemoteCatalogPaths)
            {
                var tempHandle = Addressables.LoadContentCatalogAsync(path.CatalogPath, true);
                await tempHandle.Task;
                Debug.Log($"Catalog Loaded: {path.CatalogPath}");
            }
            PlayerPrefs.SetString("problem-id-playing", $"Problem/{SampleProblemId}");
            // Proceed with Problem Loader
            NextProcess.SetActive(true);
        }
        catch (Exception ex)
        {
            Debug.LogError("Exception while loading catalogs: " + ex.Message);
        }
    }
}
