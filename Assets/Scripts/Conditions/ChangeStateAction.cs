using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeState", story: "Set [CurrentState] to [NewState]", category: "Action", id: "7e5573e60722652a16570a9a16c15f5f")]
public partial class ChangeStateAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyState> CurrentState;
    [SerializeReference] public BlackboardVariable<EnemyState> NewState;

    protected override Status OnStart()
    {
        CurrentState.Value = NewState.Value;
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

