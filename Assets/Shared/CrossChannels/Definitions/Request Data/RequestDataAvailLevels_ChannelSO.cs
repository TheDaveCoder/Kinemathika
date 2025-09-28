using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RequestDataAvailLevels_ChannelSO", menuName = "Crosschannels/Request Data/Available Levels")]
public class RequestDataAvailLevels_ChannelSO : PayloadEventChannelSO<RequestData<List<AvailableLevel>>> { }