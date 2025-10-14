using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PgManager : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    [SerializeField] private GameObject _pgPanel;
    [SerializeField] private List<string> _availablePlaygrounds;

    // Click Events

    public void HandleOpenPgMenu()
    {
        _pgPanel.SetActive(true);
    }
    public void HandleClosePgMenu()
    {
        _pgPanel.SetActive(false);
    }

    public void PlayDD()
    {
        HandlePlay("Playground/C101");
    }

    public void PlaySV()
    {
        HandlePlay("Playground/C102");
    }

    public void PlayAC()
    {
        HandlePlay("Playground/C103");
    }

    // Playground Open Event

    private void HandlePlay(string conceptId)
    {
        if (!_availablePlaygrounds.Contains(conceptId))
        {
            _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "Error", "This concept's playground is unavailable at the moment as we are still working on it. In the mean time, please try our other playgrounds and/or levels."));
            return;
        }
        PlayerPrefs.SetString("playground-id-playing", conceptId);
        PlayerPrefs.Save();
        _initConnector.SwitchToChannel.RaiseEvent(new SwitchPayload("playground", "home"));
    }
}
