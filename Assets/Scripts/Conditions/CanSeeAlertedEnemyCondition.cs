using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CanSeeAlertedEnemy", story: "[Self] can see [CurrentEnemyState] in [ConeAperture] and [VisionRange]", category: "Conditions", id: "68b91ca242de793beec00ebdb668a438")]
public partial class CanSeeAlertedEnemyCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<EnemyState> CurrentEnemyState;
    [SerializeReference] public BlackboardVariable<float> ConeAperture;
    [SerializeReference] public BlackboardVariable<float> VisionRange;

    private List<GameObject> Alerted_Enemy = new();

    public override bool IsTrue()
    {
        // Default visual to false
        bool canSee = false;

        // Search every enemy on the map
        foreach (GameObject enemy in Alerted_Enemy)
        {
            enemy.GetComponent<BehaviorGraphAgent>().GetVariable<EnemyState>("CurrentState", out CurrentEnemyState);

            // If they're not alerted, ignore them
            if (CurrentEnemyState.Value != EnemyState.Alerted)
            {
                continue;
            }

            // If they are alerted, get their direction
            Vector3 enemyDirection = enemy.transform.position - Self.Value.transform.position;

            // Check if they're in the vision cone
            if (Vector3.Dot(enemyDirection.normalized, Self.Value.transform.forward) >= ConeAperture.Value
                &&
                enemyDirection.magnitude <= VisionRange.Value)
            {
                // If so, do a raycast
                canSee = RaycastVisionCone(enemyDirection);

                // Finally break the loop and become alerted if the other alerted enemy is visible
                if (canSee)
                {
                    break;
                }
            }
        }

        return canSee;
    }

    public override void OnStart()
    {
        // If the enemies haven't been assigned yet
        if (Alerted_Enemy == null || Alerted_Enemy.Count == 0)
        {
            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                Alerted_Enemy.Add(enemy);
            }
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

        return hit.transform.gameObject.CompareTag("Enemy");
    }
}
