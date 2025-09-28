using System;
// Guide for save structure
// public class UserSaveData
// {
//     public string userId;
//     public UserProgress userProgress;
//     public List<ProblemSession> cachedProblems;
//     public List<AvailableLevel> availableLevels;
//     public DateTime timestamp;
// }

[Serializable]
public class UserProgress
{
    public string user_id { get; set; } = "";
    public string concept_id { get; set; } = "";
    public string completed_problems { get; set; } = "";
    public DateTime last_updated { get; set; }
}

[Serializable]
public class ProblemSession
{
    public string session_id;
    public string user_id;
    public string problem_id;
    public string concept_id;
    public string worksheet_id;
    public DateTime started_at;
    public DateTime ended_at;
    public string ended_status;
    public bool first_attempt_correct;
    public int attempts_to_correct;
    public int time_to_correct_ms;
    public bool mastery_valid;
    public string teacher_in_charge_id;
}

[Serializable]
public class AvailableLevel
{
    public string problem_id;
    public string worksheet_title;
    public string concept_id;
    public string title;
    public string description;
}

[Serializable]
public class SchoolInfo
{
    public string school_id;
    public string school_name;
    public string address;
    public bool is_archived;
}

[Serializable]
public class ClassInfo
{
    public string class_id;
    public string school_id;
    public string teacher_in_charge_id;
    public string class_name;
    public bool is_archived;
    public DateTime created_at;
}