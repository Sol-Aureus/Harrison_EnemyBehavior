using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CanSeePlayer", story: "[Self] can see [Player]/[Alerted_Enemy] in [ConeAperture] and [VisionRange]", category: "Conditions", id: "86ff670af851fbd6db2acb67d0dd304e")]
public partial class CanSeePlayerCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<GameObject> Alerted_Enemy;
    [SerializeReference] public BlackboardVariable<float> ConeAperture;
    [SerializeReference] public BlackboardVariable<float> VisionRange;

    public override bool IsTrue()
    {
        Vector3 playerDirection = Player.Value.transform.position - Self.Value.transform.position;
        bool canSee =
            Vector3.Dot(playerDirection.normalized, Self.Value.transform.forward) >= ConeAperture.Value
            &&
            playerDirection.magnitude <= VisionRange.Value;

        return canSee;
    }

    public override void OnStart()
    {
        // If the plyer hasn't been assigned yet
        if (Player == null || Player.Value == null)
        {
            Player.Value = GameObject.FindGameObjectWithTag("Player");
        }
    }

    public override void OnEnd()
    {
    }
}
