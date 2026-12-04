using UnityEngine;


public class AllyFleeBehaviour : SteeringBehaviour
{
    
    public override Vector3 UpdateBehaviour(SteeringAgent steeringAgent)
    {
        // turns the SteeringAgent into an AllyAgent so it can access the AllyAgent's variables and methods 
        var allySteeringAgent = steeringAgent as AllyAgent;

        // sets the target position to the agent's current position
        Vector3 targetPosition = transform.position;

        // gets the nearest enemy and stores it
        var nearestUnit = allySteeringAgent.nearestEnemy;

        // checks if there is a enemy and whether it is within 25 units of the ally agent before changing the target postition to the enemy's to use it for a calculation
        if (nearestUnit != null && (nearestUnit.transform.position - transform.position).magnitude <= 25.0f)
        {
            targetPosition = nearestUnit.transform.position;
        }

        // calculates the direction and velocity for the ally agent to effectively run away from the enemy
        desiredVelocity = Vector3.Normalize(transform.position - targetPosition) * SteeringAgent.MaxCurrentSpeed;

        
        steeringVelocity = desiredVelocity - steeringAgent.CurrentVelocity;

      
        return steeringVelocity;
    }
}
