using System;
using UnityEngine.AddressableAssets;

[System.Serializable]
public class ModalPayload
{
    public string modalKey;
    public string title;
    public string message;
    public Action OnResponse;

    public ModalPayload(string key, string title, string message, Action OnResponse = null)
    {
        this.modalKey = key;
        this.title = title;
        this.message = message;
        this.OnResponse = OnResponse;
    }
}

[System.Serializable]
public class SceneReferenceEntry
{
    public string key;
    public AssetReference sceneReference;

    public SceneReferenceEntry(string key, AssetReference sceneReference)
    {
        this.key = key;
        this.sceneReference = sceneReference;
    }
}

[System.Serializable]
public class SwitchPayload
{
    public string key;
    public string previousKey;

    public SwitchPayload(string key, string previousKey)
    {
        this.key = key;
        this.previousKey = previousKey;
    }
}

[System.Serializable]
public class RequestData<T>
{
    public string key;
    public Action<T> OnResponse;

    public RequestData(string key, Action<T> OnResponse)
    {
        this.key = key;
        this.OnResponse = OnResponse;
    }
}

[System.Serializable]
public class DownloadNewConceptPl
{
    public string NewConceptId;
    public Action OnResponse;
    public DownloadNewConceptPl(string NewConceptId, Action OnResponse)
    {
        this.NewConceptId = NewConceptId;
        this.OnResponse = OnResponse;
    }
}

[System.Serializable]
public class SaveAttemptPl
{
    public ProblemSession UserAttempt;
    public string ConceptId;
    public string ProblemId;
    public Action OnResponse;
    public SaveAttemptPl(ProblemSession userAttempt, string conceptId,  string problemId, Action OnResponse)
    {
        this.UserAttempt = userAttempt;
        this.ConceptId = conceptId;
        this.ProblemId = problemId;
        this.OnResponse = OnResponse;
    }
}