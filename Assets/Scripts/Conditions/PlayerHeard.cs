using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/PlayerHeard")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "PlayerHeard", message: "[Agent] heard the [Player] stomping around", category: "Events", id: "e2b71968220afb91bdf405abc241454e")]
public sealed partial class PlayerHeard : EventChannel<GameObject, GameObject> { }

