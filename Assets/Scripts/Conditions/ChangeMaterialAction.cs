using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeMaterial", story: "Change [Agent] material to [NewMaterial]", category: "Action", id: "f9e8c5e800f15b6896e451b37f8a7893")]
public partial class ChangeMaterialAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<Material> NewMaterial;

    protected override Status OnStart()
    {
        Agent.Value.GetComponent<MeshRenderer>().material = NewMaterial.Value;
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

