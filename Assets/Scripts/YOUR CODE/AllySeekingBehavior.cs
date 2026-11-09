using UnityEngine;

public class AllySeekingBehavior : AllySteeringBehaviour
{

   
    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        Debug.Log("ALLY SEEKING BEHAVIOUR IS RUNNING");
        var allySteeringAgent = steeringAgent as AllyAgent;

        // Default destination
        Vector3 targetPosition = allySteeringAgent.startPosition;

        // Find the nearest enemy
        var nearestEnemy = SteeringAgent.GetNearestAgent(
            transform.position,
            GameData.Instance.enemies
        );

        // Chase the enemy if it is within gun range
        if (nearestEnemy != null &&
            (nearestEnemy.transform.position - transform.position).magnitude
            <= Attack.AllyGunData.range)
        {
            targetPosition = nearestEnemy.transform.position;
        }

        desiredVelocity = Vector3.Normalize(targetPosition - transform.position)
                          * SteeringAgent.MaxCurrentSpeed;

        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;

        UnityEngine.Debug.Log("Target: " + targetPosition);
        UnityEngine.Debug.Log("Desired Velocity: " + desiredVelocity);
        UnityEngine.Debug.Log("Current Velocity: " + steeringAgent.CurrentVelocity);
        UnityEngine.Debug.Log("Steering Velocity: " + steeringVelocity);

        UnityEngine.Debug.Log("Ally: " + gameObject.name);

        UnityEngine.Debug.Log("Target Position: " + targetPosition);

        UnityEngine.Debug.Log("Desired Velocity: " + desiredVelocity);

        UnityEngine.Debug.Log("Steering Velocity: " + steeringVelocity);

        return steeringVelocity;
    }
}
