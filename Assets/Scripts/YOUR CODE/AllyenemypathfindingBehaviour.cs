
using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;

public class AllyenemypathfindingBehaviour : PathFindingBehaviour
{
    private float repathinterval = 1.5f;
    private float NextRepathTime;
    private Vector3 lastTargetPosition;
    [SerializeField] private float targetMoveThreshold = 2f;
   
   
    private SteeringAgent currentTarget;


    public override Vector3 UpdateBehaviour(SteeringAgent agent)
    {
        AllyAgent ally = agent as AllyAgent;

        // Check references before accessing them
        if (ally == null || ally.pathfinder == null)
            return base.UpdateBehaviour(agent);

      
       if (ally.pathfinder.TakeCommand)
            return base.UpdateBehaviour(agent);
        // will automatically seek enemies if TakeCommand is false
       
       
            SteeringAgent nearestEnemy = SteeringAgent.GetNearestAgent(agent.transform.position,GameData.Instance.enemies);
     
        //checks if there is any enemies, if there is none then it tells the agent that there is no target and no path to follow
            if (nearestEnemy == null)
            {
                currentTarget = null;
                SetPath(new List<Vector3>());
                return base.UpdateBehaviour(agent);
            }
            
            bool switchTarget = nearestEnemy != currentTarget;

            bool targetMoved = (nearestEnemy.transform.position - lastTargetPosition).sqrMagnitude >= targetMoveThreshold * targetMoveThreshold;
            //check if the target has changed or if the target has moved a sufficient ammount before changing the path to follow
            bool shouldRepath = switchTarget || (targetMoved && Time.time >= NextRepathTime);

        //if the condition is true it gets the the pathfinder to find a path to the current target for the ally to follow, if the condition is false uses base functionality of updatebehaviour
        if (shouldRepath) 
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            currentTarget = nearestEnemy;
        lastTargetPosition = nearestEnemy.transform.position;ally.pathfinder.RequestPath(ally,nearestEnemy.transform.position);
            stopwatch.Stop();

            UnityEngine.Debug.Log("Path calculation time: " + stopwatch.ElapsedMilliseconds + " ms" );
            NextRepathTime = Time.time + repathinterval;
        }
            
        

        return base.UpdateBehaviour(agent);
    }



}


