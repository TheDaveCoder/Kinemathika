using System.Collections;
using UnityEngine;

public class ExampleModal : MonoBehaviour
{
    [SerializeField] private ModalOpenChannelSO modalOpenChannelSO;
    [SerializeField] private ModalCloseChannelSO modalCloseChannelSO;

    public void ButtonDefClicked()
    {
        modalOpenChannelSO.RaiseEvent(new ModalPayload("modal_def", "Default Modal", "This is a default modal popup."));
    }
    public void ButtonSecClicked()
    {
        modalOpenChannelSO.RaiseEvent(new ModalPayload("modal_busy", "Secondary Modal", "This is a secondary modal popup."));
        StartCoroutine(AutoCloseAfterDelay("modal_busy", 5f));
    }

    private IEnumerator AutoCloseAfterDelay(string modalKey, float delay)
    {
        yield return new WaitForSeconds(delay);

        // Raise close event for the same modal
        modalCloseChannelSO.RaiseEvent(modalKey);
    }
}
