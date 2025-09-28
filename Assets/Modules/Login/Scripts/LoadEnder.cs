using UnityEngine;

public class LoadEnder : MonoBehaviour
{
    [Header("Init Connector")]
    [SerializeField] private InitConnector _initConnector;
    private LoadingEndChannelSO _loadingEndChannelSO;
    void OnEnable()
    {
        _loadingEndChannelSO = _initConnector.LoadingEndChannel;
        _loadingEndChannelSO.RaiseEvent();
    }
}
