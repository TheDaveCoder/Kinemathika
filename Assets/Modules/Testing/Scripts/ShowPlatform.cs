using UnityEngine;

public class ShowPlatform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(Application.platform);
        Debug.Log(RuntimePlatform.Android);
        if (Application.platform == RuntimePlatform.Android)
        {
            Debug.Log("Running on Android");
            // Load Android-specific Addressables or assets here
        }
    }
}
