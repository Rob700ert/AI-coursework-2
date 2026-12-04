using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PathFindingBehaviour : SteeringBehaviour
{
    private List<Vector3> waypoints = new List<Vector3>();
    private int currentWaypointIndex = 0;

    [SerializeField] private float waypointRadius = 0.3f;
    [SerializeField] private float stoppingRadius = 0.15f;

    //checks whether the agent is curently following a path which can be used as a condition elsewhere
    public bool HasPath => waypoints != null && currentWaypointIndex < waypoints.Count;

    public void SetPath(List<Vector3> newPath)
    {
        // gets a new path and sets the index to 0 so the agent knows it's at the start of the new path
        waypoints = newPath;
        currentWaypointIndex = 0;

        //checks if the waypoints are close enough to the agent to see if there's point of the agent going to them, if they are close enough it skips them to prevent unnecassary movement
        while (currentWaypointIndex < waypoints.Count) 
        {
        Vector3 difference = waypoints[currentWaypointIndex] - transform.position;

            difference.z = 0;

            if (difference.magnitude > waypointRadius)
                break; 
            currentWaypointIndex++;
        }
    }

    public override Vector3 UpdateBehaviour(SteeringAgent agent)
    {
        //checks if there is a path to follow, if there isn't prevents agents from moving to a non-existent path
        if (!HasPath)
        {
            desiredVelocity = Vector3.zero;
            steeringVelocity = Vector3.zero;
            return steeringVelocity;
        }
        
        //gets the current wapoint that should be targeted to calculate the direction of the target then calculate how far the target is from the agent
        Vector3 target = waypoints[currentWaypointIndex];

        
        Vector3 direction = target - agent.transform.position;
        direction.z = 0;

        float distance = direction.magnitude;
        // checks if the agent has reached the radius of the target waypoint and index is increased so it can move to the next waypoint
        if (distance < waypointRadius)
        {
            currentWaypointIndex++;
            
            // checks if the final waypoint has been reached before telling the agent that they can stop moving towards it
            if (currentWaypointIndex >= waypoints.Count)
            {
                waypoints.Clear();
                desiredVelocity = Vector3.zero;
                steeringVelocity = -agent.CurrentVelocity;
                return steeringVelocity;
            }
            //if the final waypoint has not been reached the target is changed to the next waypoint
            target = waypoints[currentWaypointIndex];
            direction = target - agent.transform.position;
            direction.z = 0;
            distance = direction.magnitude;
        }
        //if the stopping radius has not been reached then prevent the agent from continously moving in hasn't been reached calculates velocity to move
        if (distance < stoppingRadius)
        {
            desiredVelocity = Vector3.zero;
        }
        else
        {
            desiredVelocity = direction.normalized * SteeringAgent.GetMaxSpeedAllowed(agent);
        }

        //calculate how the agent should adjust its velocity
        steeringVelocity = desiredVelocity - agent.CurrentVelocity;

        return steeringVelocity;
    }
}