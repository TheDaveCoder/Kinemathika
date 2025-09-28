using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RequestDataTime_ChannelSO", menuName = "Crosschannels/Request Data/Time Stamp")]
public class RequestDataTime_ChannelSO : PayloadEventChannelSO<RequestData<DateTime>> { }