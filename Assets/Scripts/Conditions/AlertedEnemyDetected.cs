using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/AlertedEnemyDetected")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "AlertedEnemyDetected", message: "[Agent] has spotted an AlertedEnemy", category: "Events", id: "92f4a78b2e37ae3a449eda976e864aca")]
public sealed partial class AlertedEnemyDetected : EventChannel<GameObject> { }

