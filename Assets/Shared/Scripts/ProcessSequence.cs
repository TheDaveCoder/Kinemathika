using UnityEngine;

public class ProcessSequence : MonoBehaviour
{
    [SerializeField] private GameObject NextProcess;
    public void Progress()
    {
        NextProcess.SetActive(true);
    }
}
