using System;
using Unity.Behavior;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CanSeePlayer", story: "[Self] can see [Player] in [ConeAperture] and [VisionRange]", category: "Conditions", id: "86ff670af851fbd6db2acb67d0dd304e")]
public partial class CanSeePlayerCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> ConeAperture;
    [SerializeReference] public BlackboardVariable<float> VisionRange;

    public override bool IsTrue()
    {
        Vector3 playerDirection = Player.Value.transform.position - Self.Value.transform.position;
        bool canSee =
            Vector3.Dot(playerDirection.normalized, Self.Value.transform.forward) >= ConeAperture.Value
            &&
            playerDirection.magnitude <= VisionRange.Value
            &&
            RaycastVisionCone(playerDirection);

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

    /// <summary>
    /// RaycastVisionCone is used to check if the player is visble to the enemy.
    /// </summary>
    /// <returns>If the player is visible to the enemy</returns>
    public bool RaycastVisionCone(Vector3 targetDirection)
    {
        // A hit to get information on the hit
        RaycastHit hit;

        // A way to keep information on the raycast
        Ray ray = new Ray(Self.Value.transform.position, targetDirection.normalized);

        // Cast the ray in the direction of the player and store the hit information
        Physics.Raycast(ray, out hit, VisionRange.Value);

        // Draw the ray in the scene view for debugging purposes
        Debug.DrawRay(ray.origin, ray.direction * VisionRange.Value, Color.red, 0.2f);

        return hit.transform.gameObject.CompareTag("Player");
    }
}
