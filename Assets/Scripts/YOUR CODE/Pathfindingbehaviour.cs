using System.Collections.Generic;
using UnityEngine;

public class PathFindingBehaviour : SteeringBehaviour
{
    private List<Vector3> waypoints = new List<Vector3>();
    private int currentWaypointIndex = 0;

    [SerializeField] private float waypointRadius = 0.3f;
    [SerializeField] private float stoppingRadius = 0.15f;

    public bool HasPath => waypoints != null && currentWaypointIndex < waypoints.Count;

    public void SetPath(List<Vector3> newPath)
    {
        waypoints = newPath;
        currentWaypointIndex = 0;
    }

    public override Vector3 UpdateBehaviour(SteeringAgent agent)
    {
        if (!HasPath)
        {
            desiredVelocity = Vector3.zero;
            steeringVelocity = Vector3.zero;
            return steeringVelocity;
        }

        Vector3 target = waypoints[currentWaypointIndex];

        Vector3 direction = target - agent.transform.position;
        direction.z = 0;

        float distance = direction.magnitude;

        if (distance < waypointRadius)
        {
            currentWaypointIndex++;

            if (currentWaypointIndex >= waypoints.Count)
            {
                waypoints.Clear();
                desiredVelocity = Vector3.zero;
                steeringVelocity = -agent.CurrentVelocity;
                return steeringVelocity;
            }

            target = waypoints[currentWaypointIndex];
            direction = target - agent.transform.position;
            direction.z = 0;
            distance = direction.magnitude;
        }

        if (distance < stoppingRadius)
        {
            desiredVelocity = Vector3.zero;
        }
        else
        {
            desiredVelocity = direction.normalized * SteeringAgent.GetMaxSpeedAllowed(agent);
        }

        steeringVelocity = desiredVelocity - agent.CurrentVelocity;

        return steeringVelocity;
    }
}