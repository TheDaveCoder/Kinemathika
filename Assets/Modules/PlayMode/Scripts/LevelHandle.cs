using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
public class LevelHandle : MonoBehaviour
{

    [Header("AR Managers")]
    [SerializeField] private ARPlaneManager _planeManager;
    [SerializeField] private ARSession _arSession;
    [SerializeField] private ARCameraManager _arCamera;
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private LevelAssetHandle _levelAssetHandle;
    [SerializeField] private GameObject NextProcess;
    private List<QuestionInfo> questionInfos = new();
    public QuestionInfo CurrentQuestion { get; private set; }
    public int TotalQuestions { get; private set; }
    private int currentIndex = 0;
    // Curretn Question Information

    void OnEnable()
    {
        CurrentQuestion = null;
        Debug.Log("Level Handle: Setting up level handle...");
        ProblemInfo problemInfo = _levelAssetHandle.LevelProblemInfo;
        foreach (var problem in problemInfo.questions)
        {
            questionInfos.Add(new QuestionInfo(problem.question, problem.answer, problem.model));
        }
        TotalQuestions = questionInfos.Count;
        CurrentQuestion = questionInfos.First();
        NextProcess.SetActive(true);
        _initConnector.LoadingEndChannel.RaiseEvent();
    }

    public void NextQuestion()
    {
        if (questionInfos.Count - 1 == currentIndex)
        {
            Debug.Log("All questions cleared! exit now!");
            // Do modals
            ExitAR();
        }
        currentIndex++;
        CurrentQuestion = questionInfos[currentIndex];
    }

    public void ExitAR()
    {
        // Disable plane detection
        if (_planeManager != null)
        {
            _planeManager.enabled = false;

            // Destroy all spawned planes
            foreach (var plane in _planeManager.trackables)
            {
                Destroy(plane.gameObject);
            }
        }

        // Reset AR Session
        if (_arSession != null)
        {
            _arSession.enabled = false;
        }
        if (_arCamera != null)
        {
            _arCamera.enabled = false;
        }

        StartCoroutine(WaitForCleanup());
    }

    private IEnumerator WaitForCleanup()
    {
        Debug.Log("Running cleanup routine...");

        // Wait for AR components to finish cleanup
        yield return new WaitForEndOfFrame();

        // Force garbage collection
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();

        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForEndOfFrame();
        }
        Debug.Log("AR cleanup completed");

        // Now exit playmode
        ExitPlayMode();
    }

    private void ExitPlayMode()
    {
        Debug.Log("Exiting play mode after cleanup");
        _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("home", "playmode"));
    }

    public class QuestionInfo
    {
        public string question;
        public float answer;
        public GameObject model;
        public QuestionInfo(string question, float answer, GameObject model)
        {
            this.question = question;
            this.answer = answer;
            this.model = model;
        }
    }
}
