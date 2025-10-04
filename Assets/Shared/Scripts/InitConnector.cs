using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class InitConnector : MonoBehaviour
{
    [SerializeField] private string connectorId;
    [Header("Addressable Event Channels")]
    [Header("Modals")]
    [SerializeField] private AssetReferenceT<ModalOpenChannelSO> modalOpenChannelRef;
    [SerializeField] private AssetReferenceT<ModalCloseChannelSO> modalCloseChannelRef;
    [Header("Sounds")]
    [SerializeField] private AssetReferenceT<PlaySoundChannelSO> playSoundChannelRef;
    [Header("Navigation")]
    [SerializeField] private AssetReferenceT<ResetAppChannelSO> resetAppChannelRef;
    [SerializeField] private AssetReferenceT<NavigateToChannelSO> navigateToChannelRef;
    [SerializeField] private AssetReferenceT<SwitchToChannelSO> switchToChannelRef;
    [SerializeField] private AssetReferenceT<LoadingEndChannelSO> loadingEndChannelRef;
    [Header("Data Request")]
    [SerializeField] private AssetReferenceT<RequestDataAvailLevels_ChannelSO> RdAvailableLevelsChannelRef;
    [SerializeField] private AssetReferenceT<RequestDataCachedProbs_ChannelSO> RdCachedProbsChannelRef;
    [SerializeField] private AssetReferenceT<RequestDataTime_ChannelSO> RdDateTimeChannelRef;
    [SerializeField] private AssetReferenceT<RequestDataUserId_ChannelSO> RdUserIdChannelRef;
    [SerializeField] private AssetReferenceT<RequestDataUserProg_ChannelSO> RdUserProgChannelRef;
    [Header("Data Save Request")]
    [SerializeField] private AssetReferenceT<RequestSaveChannelSO> RquestSaveChannelRef;
    [Header("Asset Management")]
    [SerializeField] private AssetReferenceT<AmDownloadConcept_ChannelSO> AmDownloadConceptChannelRef;

    public ModalOpenChannelSO ModalOpenChannel { get; private set; }
    public ModalCloseChannelSO ModalCloseChannel { get; private set; }
    public PlaySoundChannelSO PlaySoundChannel { get; private set; }
    public ResetAppChannelSO ResetAppChannel { get; private set; }
    public NavigateToChannelSO NavigateToChannel { get; private set; }
    public SwitchToChannelSO SwitchToChannel { get; private set; }
    public LoadingEndChannelSO LoadingEndChannel { get; private set; }
    public RequestDataAvailLevels_ChannelSO RdAvailableLevelsChannel { get; private set; }
    public RequestDataCachedProbs_ChannelSO RdCachedProbsChannel { get; private set; }
    public RequestDataTime_ChannelSO RdDateTimeChannel { get; private set; }
    public RequestDataUserId_ChannelSO RdUserIdChannel { get; private set; }
    public RequestDataUserProg_ChannelSO RdUserProgChannel { get; private set; }
    public AmDownloadConcept_ChannelSO AmDownloadConceptChannel { get; private set; }
    public RequestSaveChannelSO RequestSaveChannel { get; private set; }

    private AsyncOperationHandle<ModalOpenChannelSO> modalOpenHandle;
    private AsyncOperationHandle<ModalCloseChannelSO> modalCloseHandle;
    private AsyncOperationHandle<PlaySoundChannelSO> playSoundHandle;
    private AsyncOperationHandle<ResetAppChannelSO> resetAppHandle;
    private AsyncOperationHandle<NavigateToChannelSO> navigateToHandle;
    private AsyncOperationHandle<SwitchToChannelSO> switchToHandle;
    private AsyncOperationHandle<LoadingEndChannelSO> loadingEndHandle;
    private AsyncOperationHandle<RequestDataAvailLevels_ChannelSO> RdAvailableLevelsHandle;
    private AsyncOperationHandle<RequestDataCachedProbs_ChannelSO> RdCachedProbsHandle;
    private AsyncOperationHandle<RequestDataTime_ChannelSO> RdDateTimeHandle;
    private AsyncOperationHandle<RequestDataUserId_ChannelSO> RdUserIdHandle;
    private AsyncOperationHandle<RequestDataUserProg_ChannelSO> RdUserProgHandle;
    private AsyncOperationHandle<AmDownloadConcept_ChannelSO> AmDownloadConceptHandle;
    private AsyncOperationHandle<RequestSaveChannelSO> RequestSaveHandle;

    private async void Awake()
    {
        (ModalOpenChannel, modalOpenHandle) = await LoadChannel(modalOpenChannelRef);
        (ModalCloseChannel, modalCloseHandle) = await LoadChannel(modalCloseChannelRef);
        (PlaySoundChannel, playSoundHandle) = await LoadChannel(playSoundChannelRef);
        (ResetAppChannel, resetAppHandle) = await LoadChannel(resetAppChannelRef);
        (NavigateToChannel, navigateToHandle) = await LoadChannel(navigateToChannelRef);
        (SwitchToChannel, switchToHandle) = await LoadChannel(switchToChannelRef);
        (LoadingEndChannel, loadingEndHandle) = await LoadChannel(loadingEndChannelRef);
        (RdAvailableLevelsChannel, RdAvailableLevelsHandle) = await LoadChannel(RdAvailableLevelsChannelRef);
        (RdCachedProbsChannel, RdCachedProbsHandle) = await LoadChannel(RdCachedProbsChannelRef);
        (RdDateTimeChannel, RdDateTimeHandle) = await LoadChannel(RdDateTimeChannelRef);
        (RdUserIdChannel, RdUserIdHandle) = await LoadChannel(RdUserIdChannelRef);
        (RdUserProgChannel, RdUserProgHandle) = await LoadChannel(RdUserProgChannelRef);
        (AmDownloadConceptChannel, AmDownloadConceptHandle) = await LoadChannel(AmDownloadConceptChannelRef);
        (RequestSaveChannel, RequestSaveHandle) = await LoadChannel(RquestSaveChannelRef);

        // Notify systems here that channels are ready
        foreach (Transform child in transform)
            child.gameObject.SetActive(true);
    }

    private async Task<(T channel, AsyncOperationHandle<T> handle)> LoadChannel<T>(AssetReferenceT<T> reference) where T : ScriptableObject
    {
        var handle = reference.LoadAssetAsync<T>();
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            return (handle.Result, handle);
        }

        Debug.LogError($"[InitConnector] Failed to load channel: {reference.RuntimeKey}");
        return (null, handle);
    }

    private void OnDestroy()
    {
        ClearSubscriptions();
        if (modalOpenHandle.IsValid()) Addressables.Release(modalOpenHandle);
        if (modalCloseHandle.IsValid()) Addressables.Release(modalCloseHandle);
        if (playSoundHandle.IsValid()) Addressables.Release(playSoundHandle);
        if (resetAppHandle.IsValid()) Addressables.Release(resetAppHandle);
        if (navigateToHandle.IsValid()) Addressables.Release(navigateToHandle);
        if (switchToHandle.IsValid()) Addressables.Release(switchToHandle);
        if (loadingEndHandle.IsValid()) Addressables.Release(loadingEndHandle);
        if (RdAvailableLevelsHandle.IsValid()) Addressables.Release(RdAvailableLevelsHandle);
        if (RdCachedProbsHandle.IsValid()) Addressables.Release(RdCachedProbsHandle);
        if (RdDateTimeHandle.IsValid()) Addressables.Release(RdDateTimeHandle);
        if (RdUserIdHandle.IsValid()) Addressables.Release(RdUserIdHandle);
        if (RdUserProgHandle.IsValid()) Addressables.Release(RdUserProgHandle);
        if (AmDownloadConceptHandle.IsValid()) Addressables.Release(AmDownloadConceptHandle);
        if (RequestSaveHandle.IsValid()) Addressables.Release(RequestSaveHandle);
    }

    public void ClearSubscriptions()
    {
        if (connectorId.Equals("init_systems"))
        {
            Debug.Log("Init Connector: Clearing init system subscriptions");
            ModalOpenChannel.OnEventRaised = null;
            ModalCloseChannel.OnEventRaised = null;
            PlaySoundChannel.OnEventRaised = null;
            ResetAppChannel.OnEventRaised = null;
            NavigateToChannel.OnEventRaised = null;
            SwitchToChannel.OnEventRaised = null;
            LoadingEndChannel.OnEventRaised = null;
        }
        else if (connectorId.Equals("base_systems"))
        {
            UnityEngine.Debug.Log("Init Connector: Clearing base system subscriptions");
            RdAvailableLevelsChannel.OnEventRaised = null;
            RdCachedProbsChannel.OnEventRaised = null;
            RdDateTimeChannel.OnEventRaised = null;
            RdUserIdChannel.OnEventRaised = null;
            RdUserProgChannel.OnEventRaised = null;
            AmDownloadConceptChannel.OnEventRaised = null;
            RequestSaveChannel.OnEventRaised = null;
        }
    }
}
