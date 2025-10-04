using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ModalEntry
{
    public string key;
    public GameObject modal;
}

public class ModalManager : MonoBehaviour
{
    [SerializeField] private ModalOpenChannelSO modalOpenChannelSO;
    [SerializeField] private ModalCloseChannelSO modalCloseChannelSO;
    [SerializeField] private List<ModalEntry> modalEntries;

    private Dictionary<string, GameObject> modalDict;

    private void Awake()
    {
        modalDict = new Dictionary<string, GameObject>();
        foreach (var entry in modalEntries)
        {
            if (!modalDict.ContainsKey(entry.key))
                modalDict.Add(entry.key, entry.modal);
        }
    }

    private void OnEnable()
    {
        GetComponentInParent<InitConnector>().ModalOpenChannel.OnEventRaised += OpenModal;
        GetComponentInParent<InitConnector>().ModalCloseChannel.OnEventRaised += CloseModal;
    }

    private void OpenModal(ModalPayload modalPayload)
    {
        if (modalDict.TryGetValue(modalPayload.modalKey, out var modal) && modal != null)
        {
            var modalPopupScript = modal.GetComponent<ModalPopup>();
            modalPopupScript.SetValues(modalPayload.title, modalPayload.message, modalPayload.OnResponse);
            modal.SetActive(true);
            modalPopupScript.Show();
        }
        else
            Debug.LogWarning($"Modal key '{modalPayload.modalKey}' not found in ModalManager.");
    }

    private void CloseModal(string key)
    {
        if (modalDict.TryGetValue(key, out var modal) && modal != null)
        {
            var modalPopupScript = modal.GetComponent<ModalPopup>();
            modalPopupScript.Hide();
        }
        else
            Debug.LogWarning($"Modal key '{key}' not found in ModalManager.");
    }
}
