using JetBrains.Annotations;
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
       // Debug.Log("Allies alive: " + aliveAllies);
      //  Debug.Log("should flee is" + shouldflee);
    }
}

