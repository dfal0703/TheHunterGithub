using UnityEngine;
using UnityEngine.AI;

public class BossAi : MonoBehaviour
{
	public NavMeshAgent agent;

	public Transform player; // HumanM_Dummy_Model이 될 예정

	public LayerMask whatIsGround, whatIsPlayer;

	// Patroling
	public Vector3 walkPoint;
	bool walkPointSet;
	public float walkPointRange;

	// Attacking
	public float timeBetweenAttacks = 5f;
	bool alreadyAttacked;

	// States
	public float sightRange, attackRange;
	public bool playerInSightRange, playerInAttackRange;

	private void Awake()
	{
		// Player 오브젝트 하위의 HumanM_Dummy_Model을 찾아 지정
		GameObject root = GameObject.Find("Player");
		if (root != null)
		{
			Transform dummy = root.transform.Find("HumanM_Dummy_Red - Greatsword");
			if (dummy != null)
			{
				player = dummy;
			}
			else
			{
				Debug.LogError("HumanM_Dummy_Red - Greatsword 찾을 수 없습니다.");
			}
		}
		else
		{
			Debug.LogError("Player 오브젝트를 찾을 수 없습니다.");
		}

		agent = GetComponent<NavMeshAgent>();
	}

	private void Update()
	{
		playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
		playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

		if (!playerInSightRange && !playerInAttackRange) Patroling();
		if (playerInSightRange && !playerInAttackRange) ChasePlayer();
		if (playerInAttackRange && playerInSightRange) AttackPlayer();
	}

	private void Patroling()
	{
		if (!walkPointSet) SearchWalkPoint();

		if (walkPointSet)
			agent.SetDestination(walkPoint);

		Vector3 distanceToWalkPoint = transform.position - walkPoint;

		if (distanceToWalkPoint.magnitude < 1f)
			walkPointSet = false;
	}

	private void SearchWalkPoint()
	{
		float randomZ = Random.Range(-walkPointRange, walkPointRange);
		float randomX = Random.Range(-walkPointRange, walkPointRange);

		walkPoint = new Vector3(transform.position.x + randomX, transform.position.y,
			transform.position.z + randomZ);
		Debug.Log(walkPoint);
		if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
			walkPointSet = true;
	}

	private void ChasePlayer()
	{
		if (player == null) return;

		agent.SetDestination(player.position);
		transform.LookAt(player);
	}

	private void AttackPlayer()
	{
		if (player == null || alreadyAttacked) return;

		agent.SetDestination(transform.position);
		transform.LookAt(player);

		/// Attack code here
		Debug.Log("공격 실행");
		///

		alreadyAttacked = true;
		Invoke(nameof(ResetAttack), timeBetweenAttacks);
	}

	private void ResetAttack()
	{
		alreadyAttacked = false;
	}
}