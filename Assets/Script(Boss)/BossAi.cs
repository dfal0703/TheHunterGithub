using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class BossAi : MonoBehaviour
{
	public Transform player;
	private BossDash bossDash;

	public float rotationDuration = 0.5f;       // 회전 시간
	public float waitBeforeRotate = 4f;         // 첫 대기 시간
	public float waitAfterRotate = 0.1f;          // 회전 후 대기 시간
	public float waitAfterDash = 3f;            // 돌진 후 대기 시간

	private bool isAttacking = false;

	private void Awake()
	{
		// 플레이어 설정
		GameObject root = GameObject.Find("Player");
		if (root != null)
		{
			Transform dummy = root.transform.Find("HumanM_Dummy_Red - Greatsword");
			if (dummy != null)
				player = dummy;
		}

		// BossDash 연결
		bossDash = GetComponent<BossDash>();
		if (bossDash == null)
			Debug.LogError("BossDash 컴포넌트를 찾을 수 없습니다.");
		else
			bossDash.onDashEnd = OnDashEnd;  // 콜백 연결
	}

	private void Start()
	{
		StartCoroutine(BossAttackLoop());
	}

	private IEnumerator BossAttackLoop()
	{
		while (true)
		{
			// 1. 돌진 쿨다운 대기
			yield return new WaitForSeconds(waitBeforeRotate);

			// 2. 플레이어 방향으로 부드럽게 회전
			yield return StartCoroutine(SmoothRotateToPlayer());

			// 3. 회전 후 2초 대기
			yield return new WaitForSeconds(waitAfterRotate);

			// 4. 돌진 시작
			if (bossDash != null)
			{
				isAttacking = true;
				bossDash.TriggerDashFromAI();
			}

			// 5. 돌진 끝날 때까지 대기
			while (isAttacking)
			{
				yield return null;
			}

			// 6. 돌진 후 쿨타임
			yield return new WaitForSeconds(waitAfterDash);
		}
	}

	private IEnumerator SmoothRotateToPlayer()
	{
		if (player == null) yield break;

		Vector3 direction = (player.position - transform.position).normalized;
		direction.y = 0f;

		if (direction == Vector3.zero) yield break;

		Quaternion startRot = transform.rotation;
		Quaternion targetRot = Quaternion.LookRotation(direction);

		float t = 0f;
		while (t < rotationDuration)
		{
			t += Time.deltaTime;
			transform.rotation = Quaternion.Slerp(startRot, targetRot, t / rotationDuration);
			yield return null;
		}

		transform.rotation = targetRot;
	}

	// BossDash에서 돌진이 끝나면 호출되는 콜백
	public void OnDashEnd()
	{
		isAttacking = false;
	}
}