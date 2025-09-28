using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RequestDataUserProg_ChannelSO", menuName = "Crosschannels/Request Data/User Progress")]
public class RequestDataUserProg_ChannelSO : PayloadEventChannelSO<RequestData<List<UserProgress>>> { }