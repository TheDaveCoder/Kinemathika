using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;

[CreateAssetMenu(fileName = "ProblemInfo", menuName = "Scriptable Objects/ProblemInfo")]
public class ProblemInfo : ScriptableObject
{
    [SerializeField]
    public string problemId;
    [SerializeField]
    public List<QuestionInfo> questions;

    [System.Serializable]

    [IncludeInSettings(true)]
    public class QuestionInfo
    {
        [SerializeField]
        public string question;
        [SerializeField]
        public float answer;
        [SerializeField]
        public GameObject model;
    }

}