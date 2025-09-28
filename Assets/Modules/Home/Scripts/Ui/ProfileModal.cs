using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class ProfileModal : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    public void OpenModal()
    {
        _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "Welcome", "<b>About Kinemathika</b><br><br>Kinemathika helps you explore the basics of motion through interactive AR simulations. Build intuition for velocity, acceleration, and more—all visualized in the real world."));
    }
}
