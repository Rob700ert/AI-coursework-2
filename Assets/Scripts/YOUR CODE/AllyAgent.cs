using UnityEngine;

public class AllyAgent : SteeringAgent
{

	
	public SteeringAgent nearestEnemy;
	private Attack.AttackType attackType = Attack.AttackType.AllyGun;

	public Vector3 startPosition;
	public AllySeekingBehavior seekingBehavior;
	protected override void InitialiseFromAwake()
	{
      
      

        Debug.Log("ADDING ALLY SEEKING BEHAVIOUR");

        seekingBehavior = gameObject.AddComponent<AllySeekingBehavior>();

        Debug.Log("Seeking Behaviour Enabled: " + seekingBehavior.enabled);
    }
    
    protected override void CooperativeArbitration(float deltaTime)
	{
		base.CooperativeArbitration(deltaTime);

        nearestEnemy = GetNearestAgent(transform.position, GameData.Instance.enemies);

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
