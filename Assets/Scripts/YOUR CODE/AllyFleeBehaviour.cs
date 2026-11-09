using UnityEngine;

public class AllyFleeBehaviour : AllySteeringBehaviour
{
    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        var allySteeringAgent = steeringAgent as AllyAgent;
        Vector3 targetPosition = transform.position;
        var nearestUnit = allySteeringAgent.nearestEnemy;
        if (nearestUnit != null && (nearestUnit.transform.position - transform.position).magnitude <= 25.0f)
        {
            targetPosition = nearestUnit.transform.position;
        }
        desiredVelocity = Vector3.Normalize(transform.position - targetPosition) * SteeringAgent.MaxCurrentSpeed;
        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;
        return steeringVelocity;
    }

    
}
