using UnityEngine;

// 보스의 꼬리 공격을 제어하는 스크립트
public class BossTailAttack : MonoBehaviour
{
    private Animator animator;
    private bool isAttacking = false;
    private bool hasHit = false; // 중복 공격 방지를 위한 플래그

    public Collider tailCollider; // 꼬리 공격용 콜라이더를 직접 연결

    public System.Action onTailAttackEnd; // 꼬리 공격 종료 시 호출될 델리게이트

    // ------------------ 사운드 관련 ------------------
    public AudioClip whipSound;            // 꼬리 휘두르는 소리
    private AudioSource audioSource;       // 오디오 소스

    void Start()
    {
        animator = GetComponent<Animator>();

        // 시작 시 콜라이더 비활성화
        if (tailCollider != null)
            tailCollider.enabled = false;
        // 오디오 소스 초기화
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    // 외부에서 꼬리 공격을 요청할 때 호출
    public void TriggerTailAttack()
    {
        if (isAttacking) return;

        isAttacking = true;
        hasHit = false;
        animator.SetTrigger("TailAttack");
        // ------------------ 공격 시작 시 휘두르는 소리 재생 (OneShot) ------------------
        if (whipSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(whipSound);
        }
        //Debug.Log("꼬리 공격 시작");
    }

    // 애니메이션 이벤트에서 호출됨 (공격 시작 타이밍)
    public void OnTailAttackStart()
    {
        if (tailCollider != null)
            tailCollider.enabled = true;
       
    }

    // 애니메이션 이벤트에서 호출됨 (공격 종료 시점)
    public void OnTailAttackEnd()
    {
        if (tailCollider != null)
            tailCollider.enabled = false;

        isAttacking = false;
        hasHit = false;

        if (onTailAttackEnd != null)
            onTailAttackEnd.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isAttacking || tailCollider == null || hasHit) return;

        if (other.CompareTag("Player"))
        {
            PlayerDamaged pd = other.GetComponent<PlayerDamaged>();
            if (pd == null) pd = other.GetComponentInParent<PlayerDamaged>();
            if (pd == null) pd = other.GetComponentInChildren<PlayerDamaged>();

            if (pd != null)
            {
                pd.TakeDamage(12);
                Debug.Log("꼬리 공격 적중. 플레이어에게 12 데미지");
                hasHit = true; // 한 번만 공격
            }
        }
    }
}
