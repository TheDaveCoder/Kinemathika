using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
public class LevelHandle : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private InitializeLevel initializeLevel;
    [SerializeField] private GameObject canvasGroup;
    private List<QuestionInfo> questionInfos = new();
    public QuestionInfo currentQuestion = null;
    private int currentIndex = 0;

    void Awake()
    {
        Debug.Log("Level Handle Loaded");
        ProblemInfo problemInfo = initializeLevel.problemInfo;
        foreach (var problem in problemInfo.questions)
        {
            questionInfos.Add(new QuestionInfo(problem.question, problem.answer, problem.model));
        }
        currentQuestion = questionInfos.First();
        canvasGroup.SetActive(true);
    }

    public void NextQuestion()
    {
        if (questionInfos.Count - 1 == currentIndex)
        {
            Debug.Log("All questions cleared! exit now!");
            // Do modals
            ExitPlayMode();
        }
        currentIndex++;
        currentQuestion = questionInfos[currentIndex];
        // Spawn new model
    }

    private void ExitPlayMode()
    {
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
