using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetSearchLocation", story: "Set [SearchLocation] to [Player] location", category: "Action", id: "7910dfcc52e8a0a862d9d40c0a6ae80e")]
public partial class SetSearchLocationAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> SearchLocation;
    [SerializeReference] public BlackboardVariable<GameObject> Player;

    protected override Status OnStart()
    {
        SearchLocation.Value = Player.Value.transform.position;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

