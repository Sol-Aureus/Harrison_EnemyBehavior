using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetTag", story: "Set [FoundPlayer] tag to [IsFound]", category: "Action", id: "bfeb1e31c1d2d256256f448d8a05b19f")]
public partial class SetTagAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> FoundPlayer;
    [SerializeReference] public BlackboardVariable<bool> IsFound;

    protected override Status OnStart()
    {
        FoundPlayer.Value = IsFound.Value;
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

