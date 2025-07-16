using UnityEngine;
using System.Collections;

public class BossAerialAttack : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rb;

    public GameObject groundIndicatorPrefab; // 바닥 범위 표시 프리팹
    private GameObject currentIndicator;

    public float floatDuration = 4f;
    public float landDamageRadius = 6f;
    public int landDamageAmount = 25;

    private bool isAttacking = false;

    public System.Action onAerialAttackEnd;

    // 애니메이션 종료 이벤트 플래그
    private bool screamEnded = false;
    private bool takeOffEnded = false;
    private bool landEnded = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        animator.applyRootMotion = false;
    }

    // 외부에서 호출
    public void TriggerAerialPattern()
    {
        if (isAttacking) return;
        StartCoroutine(AerialAttackRoutine());
    }

    private IEnumerator AerialAttackRoutine()
    {
        isAttacking = true;

        // 1. Scream 애니메이션 실행
        animator.SetTrigger("TriggerAerialAttack");
        Debug.Log("Aerial Scream 시작");

        screamEnded = false;
        yield return new WaitUntil(() => screamEnded);

        // 2. TakeOff 애니메이션 상태 진입
        animator.SetInteger("State", 1);
        Debug.Log("TakeOff 애니메이션 상태 진입");

        takeOffEnded = false;
        yield return new WaitUntil(() => takeOffEnded);

        // 3. FlyFloat 상태 진입
        animator.SetInteger("State", 2);
        Debug.Log("공중 체류 상태 (float 중)");

        // 바닥 범위 표시 생성
        if (groundIndicatorPrefab != null)
        {
            Vector3 groundPos = new Vector3(transform.position.x, 0.01f, transform.position.z);
            currentIndicator = Instantiate(groundIndicatorPrefab, groundPos, Quaternion.identity);
        }

        yield return new WaitForSeconds(floatDuration);

        // 4. Land 애니메이션 상태 진입
        animator.SetInteger("State", 3);
        Debug.Log("Land 애니메이션 상태 진입");

        // 피격 판정
        DealLandingDamage();

        // 이펙트 제거
        if (currentIndicator != null)
        {
            Destroy(currentIndicator);
        }

        landEnded = false;
        yield return new WaitUntil(() => landEnded);

        // 상태 초기화
        animator.SetInteger("State", 0);
        isAttacking = false;
        Debug.Log("Aerial 패턴 종료");

        if (onAerialAttackEnd != null)
            onAerialAttackEnd.Invoke();
    }

    // 애니메이션 이벤트: Scream 종료
    public void AnimEvent_ScreamEnd()
    {
        Debug.Log("애니메이션 이벤트: Scream 종료");
        screamEnded = true;
    }

    // 애니메이션 이벤트: TakeOff 종료
    public void AnimEvent_TakeOffEnd()
    {
        Debug.Log("애니메이션 이벤트: TakeOff 종료");
        takeOffEnded = true;
    }

    // 애니메이션 이벤트: Land 종료
    public void AnimEvent_LandEnd()
    {
        Debug.Log("애니메이션 이벤트: Land 종료");
        landEnded = true;
    }

    private void DealLandingDamage()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, landDamageRadius);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerDamaged pd = hit.GetComponent<PlayerDamaged>();
                if (pd == null) pd = hit.GetComponentInParent<PlayerDamaged>();
                if (pd == null) pd = hit.GetComponentInChildren<PlayerDamaged>();

                if (pd != null)
                {
                    pd.TakeDamage(landDamageAmount);
                    Debug.Log("광역 착지 데미지: " + landDamageAmount);
                }
            }
        }
    }

    // 디버그용 Gizmo 표시
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, landDamageRadius);
    }
}
