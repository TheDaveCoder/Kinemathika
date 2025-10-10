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

public class InitializeCatalogsTest : MonoBehaviour
{
    [SerializeField] private PlayingEventChannelSO playingEventChannelIdeal;
    [SerializeField] private FinishedEventChannelSO finishedEventChannelIdeal;
    [SerializeField] private string PathToLoad = "test";
    [SerializeField] private string ProblemToLoad = "Problems/P001";
    [SerializeField] private int QuestionNumber = 1;
    [SerializeField] private GameObject ModelConnector;
    [SerializeField] private Test_SimController UIControls;
    // private string PartAPath = "https://bsehwjfbrzvkocrzpxhj.supabase.co/storage/v1/object/public/PartA/catalog_PartA_0.1.0.bin";
    private string PartBPath = "https://bsehwjfbrzvkocrzpxhj.supabase.co/storage/v1/object/public/PartB_Android/catalog_PartB_Android_0.1.0.bin";
    private string PartCPath = "https://bsehwjfbrzvkocrzpxhj.supabase.co/storage/v1/object/public/PartC_Android/catalog_PartC_Android_0.1.0.bin";
    private string chosenPath = "";
    private Dictionary<string, string> catalogs;
    public GameObject model;
    public float correctAnswer;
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
        var handle = Addressables.LoadAssetAsync<ProblemInfo>(ProblemToLoad);
        await handle.Task;
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Asset loaded successfully!");
            ProblemInfo probInfo = handle.Result;
            correctAnswer = probInfo.questions[QuestionNumber - 1].answer;
            model = probInfo.questions[QuestionNumber - 1].model;
            ModelSpawn();
        }
        else
        {
            Debug.LogError("Failed to load asset from catalog.");
        }
    }

    public void ModelSpawn()
    {
        // Ideal Simulation
        var spawnedIdeal = Instantiate(model, ModelConnector.transform);
        int idealLayerId = LayerMask.NameToLayer("IdealSimulation");
        if (idealLayerId != -1)
            SetLayerRecursively(spawnedIdeal, idealLayerId);
        spawnedIdeal.transform.position = ModelConnector.transform.position;
        spawnedIdeal.transform.rotation = ModelConnector.transform.rotation;
        spawnedIdeal.GetComponent<ModelController>().playingEventChannel = playingEventChannelIdeal;
        spawnedIdeal.GetComponent<ModelController>().finishedEventChannel = finishedEventChannelIdeal;
        CleanIdealSimulation(spawnedIdeal, 0.5f);
        // User Simulation
        var spawnedUser = Instantiate(model, ModelConnector.transform);
        int userLayerId = LayerMask.NameToLayer("UserSimulation");
        if (userLayerId != -1)
            SetLayerRecursively(spawnedUser, userLayerId);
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

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }


    private void CleanIdealSimulation(GameObject prefab, float transparency)
    {
        DisableBillboards(prefab);
        ApplyTransparency(prefab, transparency);
    }

    private void DisableBillboards(GameObject prefab)
    {
        foreach (Billboard go in prefab.GetComponentsInChildren<Billboard>(true))
        {
            go.gameObject.SetActive(false);
        }
    }

    private void ApplyTransparency(GameObject prefab, float transparency)
    {
        foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>())
        {
            Material mat = renderer.material;
            if (mat.HasProperty("_Color"))
            {
                Color color = mat.color;
                color.a = transparency;
                mat.color = color;

                // Ensure shader supports transparency
                mat.SetFloat("_Surface", 1);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }
        }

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
