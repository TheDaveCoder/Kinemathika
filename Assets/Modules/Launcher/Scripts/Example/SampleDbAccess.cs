using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json; // for pretty-printing JSON

public class SampleDbAccess : MonoBehaviour
{
    async void Start()
    {
        var db = new SupabaseDb();
        string accessToken = PlayerPrefs.GetString("sb_access_token");
        string userId = PlayerPrefs.GetString("sb_user_id");

        // GET user progress
        List<UserProgress> progress = await db.SupabaseGetAsync<List<UserProgress>>(
            "userprogress",
            accessToken,
            "analytics"
        );
        Debug.Log(progress[0].completed_problems);
        // Debug.Log($"GET Progress: {JsonConvert.SerializeObject(progress, Formatting.Indented)}");

        // POST new progress row
        var newProgress = new UserProgress
        {
            user_id = userId,
            concept_id = "C103",
            completed_problems = ""
        };
        try
        {
            List<UserProgress> inserted = await db.SupabasePostAsync<UserProgress, List<UserProgress>>(
                "userprogress",
                newProgress,
                accessToken,
                "analytics"
            );
        }
        catch (SupabaseDbException ex)
        {
            Debug.LogError($"Supabase Error: {ex.Error.code} - {ex.Error.message}");
        }

        // PATCH existing progress
        // await db.SupabasePatchAsync(
        //     "userprogress",
        //     new { completed_problems = "1,2,3" },
        //     "?user_id=eq." + userId + "&concept_id=eq.C101",
        //     accessToken,
        //     "analytics"
        // );
        // Debug.Log("PATCH completed successfully.");
    }
}
