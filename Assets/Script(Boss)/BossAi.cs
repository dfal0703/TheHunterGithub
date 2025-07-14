using UnityEngine;
using UnityEngine.AI;

public class BossAi : MonoBehaviour
{
	public NavMeshAgent agent;
	public Transform player;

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

		// 항상 플레이어 쪽을 바라보게 함
		if (player != null && (playerInSightRange || playerInAttackRange))
		{
			Vector3 lookDirection = (player.position - transform.position).normalized;
			lookDirection.y = 0; // 수직 회전 제거
			if (lookDirection != Vector3.zero)
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), Time.deltaTime * 5f);
		}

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

		if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
			walkPointSet = true;
	}

	private void ChasePlayer()
	{
		if (player == null) return;

		agent.SetDestination(player.position);
	}

	private void AttackPlayer()
	{
		if (player == null || alreadyAttacked) return;

		agent.SetDestination(transform.position); // 멈춤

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