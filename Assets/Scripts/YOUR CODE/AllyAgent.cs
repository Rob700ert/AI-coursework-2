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
	public AllyReloadBehaviour1 reloadBehaviour1;
	public int deathcount = AllyCounter.aliveAllies;
	
	protected override void InitialiseFromAwake()
	{

		AllyCounter = gameObject.AddComponent<AllyCounter>();
		fleeBehavior = gameObject.AddComponent<AllyFleeBehaviour>();
		allyenemypathfindingBehaviour = gameObject.AddComponent<AllyenemypathfindingBehaviour>();
		seekingBehavior = gameObject.AddComponent<AllySeekingBehavior>();
		pathFindingBehaviour = allyenemypathfindingBehaviour;
		pathFindingBehaviour.enabled = true;
        pathfinder = FindFirstObjectByType<Pathfinder>();
		reloadBehaviour1 = gameObject.AddComponent<AllyReloadBehaviour1>();
		reloadBehaviour1.enabled = true;
		reloadBehaviour1.allyCounter = AllyCounter;
    }

    protected override void CooperativeArbitration(float deltaTime)
	{
        if (AllyCounter.shouldflee == true)
        {
            seekingBehavior.enabled = false;
            pathFindingBehaviour.enabled = false;
            fleeBehavior.enabled = true;
			Debug.Log("fleeing");
        }
        else
        {
            seekingBehavior.enabled = false;
            fleeBehavior.enabled = false;
            pathFindingBehaviour.enabled = true;
        }

        

        base.CooperativeArbitration(deltaTime);

		nearestEnemy = GetNearestAgent(transform.position, GameData.Instance.enemies);

		if (TimeToNextAttack <= 0 && nearestEnemy != null)
		{
			var distanceToenemy = (nearestEnemy.transform.position - transform.position).magnitude;
			if ( reloadBehaviour1.Reloading == false  && distanceToenemy <= 15.0f )
			{
				AttackWith(Attack.AttackType.AllyGun);
                reloadBehaviour1.ammocount--;
				Debug.Log(reloadBehaviour1.ammocount);
			}
			if (reloadBehaviour1.ammocount <=0) 
			{
				reloadBehaviour1.reload();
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

	protected override void UpdateDirection()
	{
		base.UpdateDirection();

		if (nearestEnemy == null)
		{
			return;
		}

		var difference = nearestEnemy.transform.position - transform.position;
		if (nearestEnemy != null && (difference).magnitude < 30.0f)
		{
			transform.up = Vector3.Normalize(new Vector3(difference.x, difference.y, 0.0f));
		}
	}
}
   
    



