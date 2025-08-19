using UnityEngine;

// 보스의 기본 공격을 제어하는 스크립트
public class BossBasicAttack : MonoBehaviour
{
    private Animator animator;
    private bool isAttacking = false;
    private bool hasHit = false; // 중복 공격 방지를 위한 플래그

    public Collider attackCollider; // 입 공격용 콜라이더를 직접 연결

    public System.Action onAttackEnd; // 공격 종료 시 호출될 델리게이트

    public AudioClip biteSound;      // 기본 공격 사운드
    private AudioSource audioSource; // 오디오 소스


    void Start()
    {
        animator = GetComponent<Animator>();

        // 시작 시 콜라이더 비활성화
        if (attackCollider != null)
            attackCollider.enabled = false;

        // 오디오 소스 초기화
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // 외부에서 공격을 요청할 때 호출
    public void TriggerBasicAttack()
    {
        if (isAttacking) return;

        isAttacking = true;
        hasHit = false;
        animator.SetTrigger("BasicAttack");
        //Debug.Log("기본공격 시작");
        // ------------------ 공격 시작 시 Bite 사운드 재생 (OneShot) ------------------
        if (biteSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(biteSound);
        }
    }

    // 애니메이션 이벤트에서 호출됨 (공격 시작 타이밍)
    public void OnBasicAttackStart()
    {
        if (attackCollider != null)
            attackCollider.enabled = true;
    }

    // 애니메이션 이벤트에서 호출됨 (공격 판정 타이밍)
    public void OnBasicAttackHit()
    {
        //Debug.Log("Boss basic attack hit check triggered.");
    }

    // 애니메이션 이벤트에서 호출됨 (공격 종료 시점)
    public void OnBasicAttackEnd()
    {
        isAttacking = false;
        hasHit = false;

        if (attackCollider != null)
            attackCollider.enabled = false;

        if (onAttackEnd != null)
            onAttackEnd.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isAttacking || attackCollider == null || hasHit) return;

        if (other.CompareTag("Player"))
        {
            PlayerDamaged pd = other.GetComponent<PlayerDamaged>();
            if (pd == null) pd = other.GetComponentInParent<PlayerDamaged>();
            if (pd == null) pd = other.GetComponentInChildren<PlayerDamaged>();

            if (pd != null)
            {
                pd.TakeDamage(10);
                //Debug.Log("기본공격 적중. 플레이어에게 10 데미지");
                hasHit = true; // 한 번만 공격
            }
        }
    }
}
