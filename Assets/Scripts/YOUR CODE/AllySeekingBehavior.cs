using UnityEngine;

public class AllySeekingBehavior : SteeringBehaviour
{
    public AllyAgent allyAgent;

    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        
        var allySteeringAgent = steeringAgent as AllyAgent;

        // Default destination
        Vector3 targetPosition = allySteeringAgent.startPosition;

        // Find the nearest enemy
        var nearestEnemy = SteeringAgent.GetNearestAgent(transform.position,GameData.Instance.enemies);

        // Chase the enemy if it is within gun range
        if (nearestEnemy != null && (nearestEnemy.transform.position - transform.position).magnitude <= Attack.AllyGunData.range)
            
        {
            targetPosition = nearestEnemy.transform.position;
           
        }
        else
        {
            allyAgent.pathFindingBehaviour.enabled = true;
        }

        desiredVelocity = Vector3.Normalize(targetPosition - transform.position) * SteeringAgent.MaxCurrentSpeed;

        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;

        

        return steeringVelocity;
    }

    
}
