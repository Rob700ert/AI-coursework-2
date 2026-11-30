using System.Runtime.InteropServices;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;

public class AllyenemypathfindingBehaviour : PathFindingBehaviour
{
    private float repathinterval = 1.5f;
    private float NextRepathTime;
    private Vector3 lastTargetPosition;
    [SerializeField] private float targetMoveThreshold = 2f;
    private float targetMoveThresholdSqr;
   
    private SteeringAgent currentTarget;


    public override Vector3 UpdateBehaviour(SteeringAgent agent)
    {
        AllyAgent ally = agent as AllyAgent;

        // Check references before accessing them
        if (ally == null || ally.pathfinder == null)
            return base.UpdateBehaviour(agent);

       // Debug.Log("Take command in enemy path is " + ally.pathfinder.TakeCommand);

        // Only automatically seek enemies when TakeCommand is false
        if (ally.pathfinder.TakeCommand == false)
        {
            SteeringAgent nearestEnemy = SteeringAgent.GetNearestAgent(agent.transform.position,GameData.Instance.enemies
            );

            if (nearestEnemy == null)
            {
                currentTarget = null;
                SetPath(new List<Vector3>());
                return base.UpdateBehaviour(agent);
            }

            bool switchTarget = nearestEnemy != currentTarget;

            bool targetMoved = (nearestEnemy.transform.position - lastTargetPosition).sqrMagnitude >= targetMoveThreshold * targetMoveThreshold;

            if (switchTarget || targetMoved || Time.time >= NextRepathTime)
            {
                currentTarget = nearestEnemy;
                lastTargetPosition = nearestEnemy.transform.position;ally.pathfinder.RequestPath(ally,nearestEnemy.transform.position
                );

                NextRepathTime = Time.time + repathinterval;
            }
        }

        return base.UpdateBehaviour(agent);
    }



}


