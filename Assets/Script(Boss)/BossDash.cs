using UnityEngine;
using System.Collections;

public class BossDash : MonoBehaviour
{
	private Rigidbody rb;
	private Animator animator;

	public float dashSpeed = 20f;
	public float dashDuration = 0.5f;

	public bool isDashing = false;
	private float dashTimer = 0f;
	private Vector3 dashDirection;
	private bool isPreparingDash = false;

	// BossAi가 대시 종료 후 콜백 등록
	public System.Action onDashEnd;

	void Start()
	{
		rb = GetComponent<Rigidbody>();
		animator = GetComponent<Animator>();
	}

	void Update()
	{
		// Blend Tree 파라미터 전달
		float blendSpeed = isDashing ? 1f : animator.GetFloat("Speed"); // 유지
		animator.SetFloat("Speed", blendSpeed);

		if (isDashing)
		{
			dashTimer -= Time.deltaTime;
			if (dashTimer <= 0f)
			{
				EndDash();
			}
		}
	}

	void FixedUpdate()
	{
		if (isDashing)
		{
			rb.linearVelocity = dashDirection * dashSpeed;
		}
		else
		{
			rb.linearVelocity = Vector3.zero;
		}
	}

	public void TriggerDashFromAI()
	{
		if (!isDashing && !isPreparingDash)
		{
			StartCoroutine(PrepareDash());
		}
	}

	IEnumerator PrepareDash()
	{
		isPreparingDash = true;

		// 이미 BossAi에서 방향 설정되었으므로 회전 생략

		// Defend 애니메이션 실행
		if (animator != null)
		{
			animator.SetTrigger("Defend");
		}

		yield return new WaitForSeconds(1.0f); // 대기 시간

		StartDash();
		isPreparingDash = false;
	}

	void StartDash()
	{
		isDashing = true;
		dashTimer = dashDuration;

		// BossAi에서 이미 회전했으므로 그 방향으로 돌진
		dashDirection = transform.forward;

		animator.SetFloat("Speed", 1f); // Run
	}

	void EndDash()
	{
		isDashing = false;
		rb.linearVelocity = Vector3.zero;

		StartCoroutine(DelayToIdle(0.8f));

		// BossAi에게 알림
		if (onDashEnd != null)
			onDashEnd.Invoke();
	}

	IEnumerator DelayToIdle(float delay)
	{
		animator.SetFloat("Speed", 1f); // 유지
		yield return new WaitForSeconds(delay);
		animator.SetFloat("Speed", 0f); // Idle
	}

	void OnCollisionEnter(Collision collision)
	{
		if (!isDashing) return;

		Transform t = collision.transform;
		while (t != null)
		{
			if (t.CompareTag("Player"))
			{
				PlayerDamaged pd = t.GetComponent<PlayerDamaged>();
				if (pd == null) pd = t.GetComponentInParent<PlayerDamaged>();
				if (pd == null) pd = t.GetComponentInChildren<PlayerDamaged>();

				if (pd != null)
				{
					pd.TakeDamage(15); // 15 데미지 직접 적용
					Debug.Log("보스 돌진! 플레이어에게 15 데미지를 입혔습니다.");
				}
				break;
			}
			t = t.parent;
		}
	}
}
