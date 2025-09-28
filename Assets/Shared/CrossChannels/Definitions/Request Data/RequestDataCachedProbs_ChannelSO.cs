using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RequestDataCachedProbs_ChannelSO", menuName = "Crosschannels/Request Data/Cached Problems")]
public class RequestDataCachedProbs_ChannelSO : PayloadEventChannelSO<RequestData<List<ProblemSession>>> { }