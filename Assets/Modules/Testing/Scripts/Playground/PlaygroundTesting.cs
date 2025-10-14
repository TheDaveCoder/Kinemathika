using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class PlaygroundTesting : MonoBehaviour
{
    [SerializeField] private string PathToLoad = "test";
    [SerializeField] private string ProblemToLoad = "Problems/P001";
    [SerializeField] private GameObject ModelConnector;
    // private string PartAPath = "https://bsehwjfbrzvkocrzpxhj.supabase.co/storage/v1/object/public/PartA/catalog_PartA_0.1.0.bin";
    private string PartBPath = "https://bsehwjfbrzvkocrzpxhj.supabase.co/storage/v1/object/public/PartB_Android/catalog_PartB_Android_0.1.0.bin";
    private string PartCPath = "https://bsehwjfbrzvkocrzpxhj.supabase.co/storage/v1/object/public/PartC/catalog_PartC_0.1.0.bin";
    private string chosenPath = "";
    private Dictionary<string, string> catalogs;
    public GameObject model;
    void Start()
    {
        // Initialize
        catalogs = new Dictionary<string, string>
        {
            // { "test", PartAPath },
            { "just", PartBPath },
            { "raph", PartCPath }
        };
        chosenPath = catalogs[PathToLoad];
        _ = InitCatalogs();
    }

    private async Task InitCatalogs()
    {
        try
        {
            AsyncOperationHandle handleC = Addressables.LoadContentCatalogAsync(chosenPath, false);
            await handleC.Task;

            // Check results
            if (handleC.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log("Catalogs loaded successfully!");
                _ = SampleSpawn();
            }
            else
            {
                Debug.LogError("One or both catalogs failed to load.");
            }
            Addressables.Release(handleC);
            return;
        }
        catch (Exception ex)
        {
            Debug.LogError("Exception while loading catalogs: " + ex.Message);
        }
    }

    private async Task SampleSpawn()
    {
        var handle = Addressables.LoadAssetAsync<GameObject>(ProblemToLoad);
        await handle.Task;
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Asset loaded successfully!");
            model = handle.Result;
            ModelSpawn();
        }
        else
        {
            Debug.LogError("Failed to load asset from catalog.");
        }
    }

    public void ModelSpawn()
    {
        // User Simulation
        var spawnedUser = Instantiate(model, ModelConnector.transform);
        spawnedUser.transform.position = ModelConnector.transform.position;
        spawnedUser.transform.rotation = ModelConnector.transform.rotation;
        // Persistent processes
        StartCoroutine(RefreshMaterials());
    }

    public void spawnPrefab(GameObject prefab)
    {
        var spawnedModel = Instantiate(prefab, ModelConnector.transform);
        StartCoroutine(RefreshMaterials());
        spawnedModel.transform.position = ModelConnector.transform.position;
        spawnedModel.transform.rotation = ModelConnector.transform.rotation;
    }

    public IEnumerator RefreshMaterials()
    {
        yield return new WaitForEndOfFrame();
        Debug.Log("Refreshing materials");

        // Use FindObjectsByType with default flags
        var renderers = FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
        var skinnedRenderers = FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None);

        foreach (var meshRenderer in renderers)
        {
            foreach (var material in meshRenderer.materials)
            {
                material.shader = Shader.Find(material.shader.name);
            }
        }

        foreach (var skin in skinnedRenderers)
        {
            foreach (var material in skin.materials)
            {
                material.shader = Shader.Find(material.shader.name);
            }
        }
    }
}
