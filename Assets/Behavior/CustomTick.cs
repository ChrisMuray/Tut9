using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/CustomTick")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "CustomTick", message: "Behavior update tick", category: "Events", id: "b199c93bee7da80863023e20a8010ec2")]
public sealed partial class CustomTick : EventChannel { }

