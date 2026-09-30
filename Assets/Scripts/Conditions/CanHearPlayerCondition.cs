using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CanHearPlayer", story: "[Self] can hear [Player] in [HearingRange]", category: "Conditions", id: "9768a6037aeffbe1bbd8649c3e2334ec")]
public partial class CanHearPlayerCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> HearingRange;

    public override bool IsTrue()
    {
        bool canHear = false;
        Vector3 playerDirection = Player.Value.transform.position - Self.Value.transform.position;
        bool isCrouching = Player.Value.GetComponent<PlayerMovementScript>().isCrouching;
        bool isSprinting = Player.Value.GetComponent<PlayerMovementScript>().isSprinting;

        if (isSprinting)
        {
            canHear = playerDirection.magnitude / 3 <= HearingRange.Value;
        }
        else if (isCrouching)
        {
            canHear = false;
        }
        else
        {
            canHear = playerDirection.magnitude <= HearingRange.Value;
        }


        return canHear;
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
