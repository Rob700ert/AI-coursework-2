
using OpenCover.Framework.Model;
using UnityEngine;

public class AllyCounter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
     public static int aliveAllies = 0;
    public bool shouldflee = false;
    // Update is called once per frame
   public void Update()
    {
        // summary: checks how many ally agents there are and if they're health is above 0 they increase the alive allies count 
        // if the ally agents health is below 0 it decrease the count, if the count reaches 4 or less the ally agents run away
        aliveAllies = 0;
        SteeringAgent[] agents = FindObjectsByType<SteeringAgent>(FindObjectsSortMode.None);

        foreach (SteeringAgent agent in agents)
        {
            if (agent is AllyAgent && agent.Health > 0)
            {
                aliveAllies++;
            }
        }
        if (aliveAllies <=4) 
        { 
        shouldflee = true;
        }
   
    }
}

