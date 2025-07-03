using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    private Rigidbody rb;
    private Animator animator;

    public Transform player;
    public float dashSpeed = 20f;
    public float dashDuration = 0.5f;

    public bool isDashing = false;
    private float dashTimer = 0f;
    private Vector3 dashDirection;
    private bool isPreparingDash = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    void Update()
    {
        // 스페이스로 돌진 준비
        if (Input.GetKeyDown(KeyCode.Space) && !isDashing && !isPreparingDash)
        {
            StartCoroutine(PrepareDash());
        }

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
            // rb.linearVelocity 는 Unity 2023.1.0 이후 deprecated 됨. rb.velocity로 변경 권장
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    IEnumerator PrepareDash()
    {
        isPreparingDash = true;

        // 플레이어 방향으로 회전
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;
        if (direction != Vector3.zero)
            transform.forward = direction;

        // Defend 애니메이션 실행
        if (animator != null)
        {
            animator.SetTrigger("Defend");
        }

        yield return new WaitForSeconds(1.0f); // 대기 시간

        // Run 애니메이션은 Speed=1로 Blend Tree 진입
        StartDash();

        isPreparingDash = false;
    }

    void StartDash()
    {
        isDashing = true;
        dashTimer = dashDuration;
        dashDirection = (player.position - transform.position).normalized;
        animator.SetFloat("Speed", 1f); // Run
    }

    void EndDash()
    {
        isDashing = false;
        rb.linearVelocity = Vector3.zero;

        // Run 0.8초(기존 0.5초 + 0.3초) 더 유지 후 Idle 모션이 자연스럽기 위해
        StartCoroutine(DelayToIdle(0.8f));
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
                    pd.isAttacked = true;
                    Debug.Log("플레이어 피격됨!");
                }
                break;
            }
            t = t.parent;
        }
    }
}