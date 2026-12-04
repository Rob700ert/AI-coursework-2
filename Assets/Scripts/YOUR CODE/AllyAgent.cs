using UnityEngine;

public class AllyAgent : SteeringAgent
{


	public SteeringAgent nearestEnemy;

	private Attack.AttackType attackType = Attack.AttackType.AllyGun;

	public AllyCounter AllyCounter;

	public Vector3 startPosition;

	public AllySeekingBehavior seekingBehavior;

	public AllyFleeBehaviour fleeBehavior;

	public Pathfinder pathfinder;

	public PathFindingBehaviour pathFindingBehaviour;

	public AllyenemypathfindingBehaviour allyenemypathfindingBehaviour;

	public AllyReload reloadBehaviour1;

	public int deathcount = AllyCounter.aliveAllies;

	
	//adds the behaviours and counter script's to the agent since the agents are created once the scene is playing which makes adding them in the inspector inpossible
	protected override void InitialiseFromAwake()
	{

		AllyCounter = gameObject.AddComponent<AllyCounter>();

		fleeBehavior = gameObject.AddComponent<AllyFleeBehaviour>();

		allyenemypathfindingBehaviour = gameObject.AddComponent<AllyenemypathfindingBehaviour>();

	 

		pathFindingBehaviour = allyenemypathfindingBehaviour;
		pathFindingBehaviour.enabled = true;
        pathfinder = FindFirstObjectByType<Pathfinder>();

		reloadBehaviour1 = gameObject.AddComponent<AllyReload>();
		reloadBehaviour1.enabled = true;
		//passes a reference of ally counter to the reload script so it can access it in the scene
		reloadBehaviour1.allyCounter = AllyCounter;
    }

	// checks whether the Flee behaviour should be enabled instead of the pathfinding behaviour so the agents try to go to the enemies and run from them at the same time
    protected override void CooperativeArbitration(float deltaTime)
	{
        if (AllyCounter.shouldflee == true)
        {
       
            pathFindingBehaviour.enabled = false;
            fleeBehavior.enabled = true;
			
        }
        else
        {
            
            fleeBehavior.enabled = false;
            pathFindingBehaviour.enabled = true;
        }
		Debug.Log(pathfinder.TakeCommand);
        
		// uses the base functionallity of cooperativeArbitration
        base.CooperativeArbitration(deltaTime);

        float DistancetoEnemy = 0;

        // stores the position of the closest enemy to the agent into nearestEnemy by accessing the steering agents GetnearestAgent method List
        nearestEnemy = GetNearestAgent(transform.position, GameData.Instance.enemies);

		//checks if there are any enemies left so it doesn't try to look for a gameobject that doesn't exist and throw out a error
		if (nearestEnemy != null) 
		{
			// calculates the distance from between the ally agent and enemy agent and stores it as a variable to use later
            DistancetoEnemy = (nearestEnemy.transform.position - transform.position).magnitude;
		}
        
		//checks that the timeToNextAttack timer is has hit 0 and checks if there's a enemy before continuing
		if (TimeToNextAttack <= 0 && nearestEnemy != null)
		{
			
			

			// checks that the agent is not reloading,  the agent is close enough to the enemy and that agent can see the enemy to attack
			if ( reloadBehaviour1.Reloading == false  && DistancetoEnemy <= 15.0f && EnemyInSight(DistancetoEnemy))
			{
				// shoots, reduces the ammo count and checks if the agent is out of ammo, if there is no ammo calls reload
				AttackWith(Attack.AttackType.AllyGun);
                reloadBehaviour1.ammocount--;
				
			}
			if (reloadBehaviour1.ammocount <=0) 
			{
				reloadBehaviour1.reload();
			}
			// checks if the player is close enough to enemy and can see it before using a melee attack
			if (DistancetoEnemy <= 2f && EnemyInSight(DistancetoEnemy)) 
			{
			AttackWith(Attack.AttackType.Melee);
				
			}

			
		}



		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			attackType = Attack.AttackType.Melee;
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			attackType = Attack.AttackType.AllyGun;
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			attackType = Attack.AttackType.AllyRocket;
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			attackType = Attack.AttackType.Grenade;
		}
		if (Input.GetKey(KeyCode.Space))
		{
			if (attackType == Attack.AttackType.AllyRocket && GameData.Instance.AllyRocketsAvailable <= 0)
			{
				attackType = Attack.AttackType.AllyGun;
			}

			AttackWith(attackType);
		}

	}

	//checks whether the terrain is block the agents view of the enemy
    private bool EnemyInSight(float distance)
    {
		//checks if there are any enemies before continuing
        if (nearestEnemy == null)
        {
            return false;
        }
		
       Vector2 start = transform.position;

		Vector2 end = nearestEnemy.transform.position;

		

		
		//sees how many points will checked in the distance between the ally and enemy
		int steps = Mathf.CeilToInt(distance * 4);
		
		//checks each of those points and makes them into map coordinates
		for (int i = 1; i < steps; i++) 
		{

		Vector2 position = Vector2.Lerp(start, end,(float) i / steps);

			int mapx = Mathf.FloorToInt(position.x);
			int mapy = Mathf.FloorToInt(position.y);

			if(mapx < 0 || mapx >= Map.MapWidth || mapy < 0 || mapy >= Map.MapHeight) 
			{
				return false;
			}

			// checks if the those coordinates are in the map and if they terrain is a tree, if it is then the enemy can't be seen 
			if (GameData.Instance.Map.GetTerrainAt(mapx, mapy) == Map.Terrain.Tree)
			{
				return false;
			}
		}
		return true;
    }

    protected override void UpdateDirection()
	{
		
		base.UpdateDirection();
		// check if there is a enemy incase running the rest of the method is uneccesary
		if (nearestEnemy == null)
		{
			return;
		}
		//calculate the direction towards the nearestenemy so the ally can correctly face the enemy
		var difference = nearestEnemy.transform.position - transform.position;
		
		//checks if the distance between the agent and enemy is below 30 units to make sure the they are close enough before rotating the ally to face the enemy
		if (difference.magnitude < 30.0f)
		{
			transform.up = new Vector3(difference.x, difference.y, 0.0f).normalized;
		}
	}
}
   
    



