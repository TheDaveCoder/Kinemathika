using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Linq;
using System;
using System.Threading.Tasks;
using UnityEngine.UI;
using Unity.VisualScripting;
public class MainmenuRenderUi : MonoBehaviour
{
    [SerializeField] private TMP_Text userName;
    [SerializeField] private GameObject levelsContainer;
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private Image _conceptSwitcherImage;
    [Header("Prefabs")]
    [SerializeField] private GameObject problemSetPrefab;
    [SerializeField] private List<ButtonPrefab> buttonPrefabs;
    [SerializeField] private List<ConceptImage> conceptImages;
    private Dictionary<string, GameObject> btnPrefabMap = new Dictionary<string, GameObject>();
    private Dictionary<string, Sprite> conceptImageMap = new Dictionary<string, Sprite>();
    private string loadedConcept = "";
    private bool firstLoaded = true;

    public string GetLoadedConcept() { return loadedConcept; }
    // Update status
    private TaskCompletionSource<bool> _refreshCompletionSource;
    public Task RefreshCompleted => _refreshCompletionSource?.Task ?? Task.CompletedTask;


    void Awake()
    {
        // Map Button Prefabs
        btnPrefabMap.Clear();
        foreach (var prefab in buttonPrefabs)
        {
            // Assuming ButtonPrefab has a string ID field
            if (!btnPrefabMap.ContainsKey(prefab.key))
            {
                btnPrefabMap.Add(prefab.key, prefab.prefab);
            }
            else
            {
                Debug.LogWarning($"Duplicate button prefab id: {prefab.prefab}");
            }
        }
        foreach (var image in conceptImages)
        {
            if (!conceptImageMap.ContainsKey(image.key))
            {
                conceptImageMap.Add(image.key, image.iamageReference);
            }
            else
            {
                Debug.LogWarning($"Duplicate button image id: {image.iamageReference}");
            }
        }
    }

    void OnEnable()
    {
        // Get current concept from PlayerPrefs
        string currentConcept = PlayerPrefs.GetString("current-concept");

        // Update UI if loadedConcept is empty or different from current
        if (loadedConcept != currentConcept)
        {
            Debug.Log("Updating Menu Ui..");
            loadedConcept = currentConcept;
            _refreshCompletionSource = new TaskCompletionSource<bool>();
            _ = UpdateUi(loadedConcept);
        }
    }

    private async Task<List<AvailableLevel>> GetAvailableLevelsAsync()
    {
        var tcs = new TaskCompletionSource<List<AvailableLevel>>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdAvailableLevelsChannel.RaiseEvent(
            new RequestData<List<AvailableLevel>>(
                "availableLevels",
                availableLevels => tcs.TrySetResult(availableLevels)
            )
        );

        // Wait for the callback to be invoked
        return await tcs.Task;
    }

    private async Task<List<UserProgress>> GetUserProgress()
    {
        var tcs = new TaskCompletionSource<List<UserProgress>>();

        // Raise event with a callback that completes the Task
        GetComponentInParent<InitConnector>().RdUserProgChannel.RaiseEvent(
            new RequestData<List<UserProgress>>(
                "userProgress",
                userProgress => tcs.TrySetResult(userProgress)
            )
        );

        // Wait for the callback to be invoked
        return await tcs.Task;
    }

    private void RenderButtons(List<ButtonInstanceData> buttonDataList, GameObject container)
    {
        foreach (var buttonData in buttonDataList)
        {
            if (btnPrefabMap.TryGetValue(buttonData.state, out GameObject btnPrefab))
            {
                var buttonGO = Instantiate(btnPrefab, container.transform);
                var problemButtonScript = buttonGO.GetComponent<ProblemButton>();
                buttonGO.GetComponent<ButtonClick_SecondaryPF>().UpdateChannels(_initConnector);
                problemButtonScript.ProblemId = buttonData.id;
                problemButtonScript.State = buttonData.state;
                problemButtonScript.problemTitle.text = buttonData.title;
                problemButtonScript.problemDesc.text = buttonData.description;
            }
            else
            {
                Debug.LogWarning($"No prefab found for state {buttonData.state}");
            }
        }
    }

    public async Task UpdateUi(string newConcept)
    {
        // Set user name
        userName.text = userName.text.Replace("%USER%", PlayerPrefs.GetString("sb_name"));

        // Set concept switcher image
        _conceptSwitcherImage.sprite = conceptImageMap[PlayerPrefs.GetString("current-concept")];

        // Reset levelsContainer
        foreach (Transform child in levelsContainer.transform)
        {
            Destroy(child.gameObject);
        }

        // Get available levels and user progress
        Debug.Log("Attempting to load user data");
        List<AvailableLevel> availableLevels = await GetAvailableLevelsAsync();
        List<UserProgress> userProgresses = await GetUserProgress();
        Debug.Log("Loaded data.");

        // Insert problem sets
        // 1. Filter by current concept
        var conceptLevels = availableLevels
            .Where(l => l.concept_id == newConcept)
            .ToList();
        var conceptCompletions = userProgresses.Where(l => l.concept_id == newConcept).ToList();
        List<string> completedIds = conceptCompletions[0].completed_problems.Split(", ").ToList();
        Debug.Log("Completed Ids: " + completedIds.Count);

        // 2. Group by worksheet_id
        var grouped = conceptLevels
            .GroupBy(l => l.worksheet_title)
            .ToDictionary(g => g.Key, g => g.ToList());

        // 3. Instantiate ProblemSets
        bool currentLevelRetrieved = false;
        foreach (var worksheetGroup in grouped)
        {
            string worksheetId = worksheetGroup.Key;
            List<AvailableLevel> problems = worksheetGroup.Value;
            // Sort by problem ID
            var sortedProblems = problems.OrderBy(b => b.problem_id).ToList();

            // Instantiate ProblemSet prefab
            GameObject problemSetGO = Instantiate(problemSetPrefab, levelsContainer.transform);

            // Set worksheet TMP
            WorksheetId worksheet = problemSetGO.GetComponent<WorksheetId>();
            worksheet.problemSetTitle.text = worksheetId;

            // Render levels
            List<ButtonInstanceData> buttonDataList = new();

            foreach (var level in sortedProblems)
            {
                if (completedIds.Contains(level.problem_id))
                {
                    buttonDataList.Add(new ButtonInstanceData { id = level.problem_id, state = "fin", title = level.title, description = level.description });

                }
                else if (!currentLevelRetrieved)
                {
                    buttonDataList.Add(new ButtonInstanceData { id = level.problem_id, state = "play", title = level.title, description = level.description });
                    currentLevelRetrieved = true;
                }
                else
                {
                    buttonDataList.Add(new ButtonInstanceData { id = level.problem_id, state = "locked", title = level.title, description = level.description });
                }
            }

            RenderButtons(buttonDataList, worksheet.buttonsContainer);
        }
        if (firstLoaded)
        {
            _initConnector.LoadingEndChannel.RaiseEvent();
            firstLoaded = false;
        }
        _initConnector.ModalCloseChannel.RaiseEvent("modal_busy");
        _refreshCompletionSource?.SetResult(true);
    }
}

[Serializable]
public class ButtonPrefab
{
    public string key;
    public GameObject prefab;
}