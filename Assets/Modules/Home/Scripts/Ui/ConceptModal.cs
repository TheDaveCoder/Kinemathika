using UnityEngine;

public class ConceptModal : MonoBehaviour
{
    [SerializeField] private InitConnector _initConnector;
    public void OpenModal()
    {
        _initConnector.ModalOpenChannel.RaiseEvent(new ModalPayload("modal_info", "Concepts?", "Start with the building blocks of motion:<br><br><b>Distance & Displacement - </b> understanding how far and in what direction objects move. <br><b>Speed & Velocity - </b>comparing how fast motion happens, with and without direction.<br><b>Acceleration - </b>seeing how motion changes over time.<br><br>Each concept comes alive through AR simulations, so you can see and experience how motion works."));
    }
}
