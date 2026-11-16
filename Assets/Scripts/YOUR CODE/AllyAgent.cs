using UnityEngine;

public class AllyAgent : SteeringAgent
{

	
	public SteeringAgent nearestEnemy;
	private Attack.AttackType attackType = Attack.AttackType.AllyGun;

	public Vector3 startPosition;
	public AllySeekingBehavior seekingBehavior;
	public AllyFleeBehaviour fleeBehavior;
	public Pathfinder pathfinder;
	public PathFindingBehaviour pathFindingBehaviour;


	protected override void InitialiseFromAwake()
	{


        fleeBehavior = gameObject.AddComponent<AllyFleeBehaviour>();
		pathFindingBehaviour = gameObject.AddComponent<PathFindingBehaviour>();
		//pathfinder = gameObject.AddComponent<Pathfinder>();
        seekingBehavior = gameObject.AddComponent<AllySeekingBehavior>();
		//seekingBehavior.enabled = true;
		//fleeBehavior.enabled = false;
		//pathfinder.enabled = true;
pathFindingBehaviour.enabled = true;
    }

    protected override void CooperativeArbitration(float deltaTime)
    {
        bool followingPath = pathFindingBehaviour != null && pathFindingBehaviour.HasPath;

        if (followingPath)
        {
            seekingBehavior.enabled = false;
            fleeBehavior.enabled = false;
        }
        else
        {
            if (AgentCreator.AllySteeringAgentTypes.Length < 5)
            {
                seekingBehavior.enabled = false;
                fleeBehavior.enabled = true;
            }
            else
            {
                seekingBehavior.enabled = true;
                fleeBehavior.enabled = false;
            }
        }

        base.CooperativeArbitration(deltaTime);

        nearestEnemy = GetNearestAgent(transform.position, GameData.Instance.enemies);

		if (TimeToNextAttack <= 0 && nearestEnemy != null)
		{
			var distanceToenemy = (nearestEnemy.transform.position - transform.position).magnitude;
			if (distanceToenemy <= 15.0f)
			{
				AttackWith(Attack.AttackType.AllyGun);
			}		


		}

		if (AgentCreator.AllySteeringAgentTypes.Length < 5)
		{
			seekingBehavior.enabled = false;
			fleeBehavior.enabled = true;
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
			if(attackType == Attack.AttackType.AllyRocket && GameData.Instance.AllyRocketsAvailable <= 0)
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
