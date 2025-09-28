using System;
using TMPro;
using UnityEngine;

[Serializable]
public class PlayBtnClickPL
{
    public string ProblemId;
    public string ProblemTitle;
    public string ProblemDesc;
    public string State;

    public PlayBtnClickPL(string problemId, string problemTitle, string problemDesc, string state)
    {
        this.ProblemId = problemId;
        this.ProblemTitle = problemTitle;
        this.ProblemDesc = problemDesc;
        this.State = state;
    }
}

[Serializable]
public class ScreenReferenceEntry
{
    public string Key;
    public RectTransform ScreenReference;

    public ScreenReferenceEntry(string key, RectTransform screenReference)
    {
        this.Key = key;
        this.ScreenReference = screenReference;
    }
}


[Serializable]
public class ConceptImage
{
    public string key;
    public Sprite iamageReference;
}

public class ButtonInstanceData
{
    public string id;
    public string state;
    public string title;
    public string description;
}

[Serializable]
public class ProgressEntry
{
    public string Key;
    public ProgressPayload Progress;
}
[Serializable]
public class ProgressPayload
{
    public RectTransform ProgressReference;
    public TMP_Text ProgressText;
}
// public class ProgressRecords
// {
//     public string Key;
//     public Vector3 Scale;
// }