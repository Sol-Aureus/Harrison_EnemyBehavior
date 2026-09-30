using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/PlayerDetected")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "PlayerDetected", message: "[Agent] has spotted the [Player]", category: "Events", id: "f8ba0bee580ed619a7fcaeb2fbf523b7")]
public sealed partial class PlayerDetected : EventChannel<GameObject, GameObject> { }

