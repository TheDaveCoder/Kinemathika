using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using System.Linq;
using TMPro;

public class GameStateManager : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private LevelHandle _levelHandle;
    [SerializeField] private GameObject _questionCompletePanel;
    [SerializeField] private GameObject _problemCompletePanel;
    [SerializeField] private TMP_Text _successMessage;
    [SerializeField] private TMP_Text _successSubMessage;
    [SerializeField] private TMP_Text _attemptStat;
    [SerializeField] private TMP_Text _timeStat;
    public void HandleQuestionCompleted(Action onComplete = null)
    {
        _initConnector.PlaySoundChannel.RaiseEvent("correct");
        StartCoroutine(ShowQuestionCompletePanel(onComplete));
    }

    public void HandleProblemCompleted(DateTime startDateTime, int totalAttempts)
    {
        // Show success
        string role = PlayerPrefs.GetString("sb_role");
        HandleQuestionCompleted(async () =>
        {
            // Prepare statistics
            TimeSpan timeTaken = DateTime.UtcNow - startDateTime;
            int milliseconds = (int)timeTaken.TotalMilliseconds;
            string currentProblem = PlayerPrefs.GetString("problem-id-playing");
            string teacherId = PlayerPrefs.GetString("sb_teacher_in_charge_id");
            List<string> ids = currentProblem.Split('-').ToList();
            // Debugs
            Debug.Log("Current Problem ID: " + currentProblem);
            Debug.Log("IDs Count: " + ids.Count);
            foreach (var id in ids)
            {
                Debug.Log("ID: " + id);
            }
            // Debugs end
            string conceptId = ids[0];
            string worksheetId = ids[1];
            string problemId = ids[2];
            int lastHyphenIndex = currentProblem.LastIndexOf('-');
            string worksheetIdPl = currentProblem.Substring(0, lastHyphenIndex);
            var userAttempt = new ProblemSession
            {
                user_id = PlayerPrefs.GetString("sb_user_id"),
                problem_id = currentProblem,
                concept_id = conceptId,
                worksheet_id = worksheetIdPl,
                started_at = startDateTime,
                ended_at = DateTime.UtcNow,
                ended_status = "correct",
                first_attempt_correct = totalAttempts > 1 ? false : true,
                attempts_to_correct = totalAttempts,
                time_to_correct_ms = milliseconds,
                mastery_valid = true,
                teacher_in_charge_id = teacherId
            };
            // Attempt Save
            if (role == "student")
            {
                Debug.Log("Game State Manager: Detected student role, uploading statistics...");
                await UploadStatistics(userAttempt, conceptId, currentProblem);
            }
            // Format and show problem complete panel
            // Concept
            int formattedConcept = int.Parse(conceptId.Substring(1)) - 100;
            string formattedConceptStr = "";
            if (formattedConcept == 1)
            {
                formattedConceptStr = "Distance and Displacement";
            }
            else if (formattedConcept == 2)
            {
                formattedConceptStr = "Speed and Velocity";
            }
            else if (formattedConcept == 3)
            {
                formattedConceptStr = "Acceleration";
            }
            // Difficulty
            string formattedDifficulty = "";
            if (worksheetId == "W001")
            {
                formattedDifficulty = "Easy";
            }
            else if (worksheetId == "W002")
            {
                formattedDifficulty = "Medium";
            }
            else if (worksheetId == "W003")
            {
                formattedDifficulty = "Hard";
            }
            // Problem
            int formattedProblem = int.Parse(problemId.Substring(1));
            if (totalAttempts > 1)
            {
                _successMessage.text = "Nice Work!";
            }
            else
            {
                _successMessage.text = "Perfect Attempt!";
            }
            string submessage = _successSubMessage.text;
            submessage = submessage.Replace("%QUESNO%", formattedProblem.ToString());
            submessage = submessage.Replace("%DIFF%", formattedDifficulty);
            submessage = submessage.Replace("%CONCEPT%", formattedConceptStr);
            _successSubMessage.text = submessage;
            _attemptStat.text = totalAttempts.ToString();
            _timeStat.text = string.Format("{0:D2}:{1:D2}", timeTaken.Minutes, timeTaken.Seconds);
            _problemCompletePanel.SetActive(true);
        });
    }

    // Utility Functions
    // -------------------------------
    private IEnumerator ShowQuestionCompletePanel(Action onComplete = null)
    {
        _questionCompletePanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        onComplete?.Invoke();
        _questionCompletePanel.SetActive(false);
    }

    private async Task UploadStatistics(ProblemSession userAttempt, string conceptId, string problemId)
    {
        TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
        _initConnector.RequestSaveChannel.RaiseEvent(new SaveAttemptPl(userAttempt, conceptId, problemId, () =>
        {
            tcs.SetResult(true);
        }));
        await tcs.Task;
    }

    // Handle Clicks
    // -------------------------------
    public void OnMainMenuBtnClicked()
    {
        PlayerPrefs.SetString("current_problem_id", "");
        PlayerPrefs.Save();
        _levelHandle.ExitAR();
        _initConnector.SwitchToChannel.RaiseEvent(
            new SwitchPayload("home", "playmode")
        );
    }
}
