using UnityEngine;
using System.Collections;

// 보스의 돌진 공격을 제어하는 스크립트
public class BossDash : MonoBehaviour
{
    private Rigidbody rb;
    public Animator animator;

    public float dashSpeed = 16f;          // 돌진 속도
    public float dashDuration = 0.6f;      // 돌진 지속 시간

    public bool isDashing = false;
    private float dashTimer = 0f;
    private Vector3 dashDirection;
    private bool isPreparingDash = false;
    private bool hasHit = false;           // 중복 공격 방지를 위한 플래그

    public System.Action onDashEnd;        // 돌진 종료 콜백

    public AudioClip windSound;            // 돌진 바람 소리
    private AudioSource audioSource;       // 오디오 소스

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        // 오디오 소스 초기화
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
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

    // BossAi에서 호출하는 돌진 준비 및 Defend 애니메이션 재생 함수
    public void TriggerDashFromAI()
    {
        if (!isPreparingDash && !isDashing)
        {
            StartCoroutine(PrepareDash());
        }
    }

    // 돌진 준비 코루틴 (Defend 애니메이션 대기)
    IEnumerator PrepareDash()
    {
        isPreparingDash = true;

        // Defend 애니메이션 실행
        if (animator != null)
        {
            animator.SetTrigger("Defend");
        }

        if (windSound != null && audioSource != null)
        {
            audioSource.clip = windSound;
            audioSource.loop = true;
            audioSource.Play();
        }
        // Defend 애니메이션 재생 시간 대기 (예: 0.7초)
        yield return new WaitForSeconds(1f);
        
        StartDash();
        isPreparingDash = false;
    }

    // 돌진 시작
    private void StartDash()
    {
        isDashing = true;
        hasHit = false;
        dashTimer = dashDuration;
        dashDirection = transform.forward;
        // ------------------ 돌진 시작 시 바람 소리 재생 ------------------
        
    }

    // 돌진 종료 처리
    private void EndDash()
    {
        isDashing = false;
        rb.linearVelocity = Vector3.zero;

        // ------------------ 돌진 종료 시 바람 소리 정지 ------------------
        if (audioSource != null && audioSource.clip == windSound)
        {
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = null;
        }

        StartCoroutine(DelayToIdle(1.0f)); // 애니메이션 자연스럽게 종료

        if (onDashEnd != null)
            onDashEnd.Invoke();
    }

    // 애니메이션을 자연스럽게 Idle로 전환하는 딜레이
    private IEnumerator DelayToIdle(float delay)
    {
        yield return new WaitForSeconds(delay);
        // Idle 전환이 필요하면 여기서 처리
    }

    // 돌진 중 플레이어 충돌 체크 및 데미지 적용
    void OnCollisionEnter(Collision collision)
    {
        if (!isDashing || hasHit) return;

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
                    pd.TakeDamage(20);
                    //Debug.Log("대시 공격 적중. 플레이어에게 15 데미지");
                    hasHit = true; // 중복 충돌 방지
                }
                break;
            }
            t = t.parent;
        }
    }

    // Defend 애니메이션 마지막 프레임에서 호출하는 함수
    public void OnDefendEnd()
    {
        // 돌진 시작 처리
        StartDash();
        isPreparingDash = false;
    }
}
