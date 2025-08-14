using UnityEngine;
using System.Collections;

public class BossAerialAttack : MonoBehaviour
{
    private Animator animator;
    private Rigidbody rb;

    public float landDamageRadius = 20f;
    public int landDamageAmount = 50;

    private bool isAttacking = false;

    public System.Action onAerialAttackEnd;
    public Material debugCircleMaterial; // 인스펙터에서 할당

    // 애니메이션 종료 이벤트 플래그
    private bool screamEnded = false;
    private bool takeOffEnded = false;
    private bool landEnded = false;
    private BossAi bossAi;

    public AudioClip landSound;                // 착지 시 재생될 사운드
    private AudioSource landAudioSource;         // 오디오 소스

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        animator.applyRootMotion = false;
    }
	private void Start()
	{
        landAudioSource = GetComponent<AudioSource>();
        if (landAudioSource == null)
            landAudioSource = gameObject.AddComponent<AudioSource>();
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
        //Debug.Log("Aerial Scream 시작");

        yield return new WaitUntil(() => screamEnded);
        
        // 2. TakeOff 애니메이션 상태 진입
        animator.SetInteger("State", 1);
        //Debug.Log("TakeOff 애니메이션 상태 진입");

        takeOffEnded = false;
        yield return new WaitUntil(() => takeOffEnded);

        // 3. Land 애니메이션 상태 진입
        animator.SetInteger("State", 2);
        //Debug.Log("Land 애니메이션 상태 진입");
        
        landEnded = false;
        yield return new WaitUntil(() => landEnded);

        if (landSound != null && landAudioSource != null)
            landAudioSource.PlayOneShot(landSound);
        // 착지 범위 표시 및 데미지 처리 코루틴 실행
        yield return StartCoroutine(LandingDamageRoutine());
    

        // 상태 초기화
        animator.SetInteger("State", 0);
        isAttacking = false;
        //Debug.Log("Aerial 패턴 종료");

        if (onAerialAttackEnd != null)
            onAerialAttackEnd.Invoke();
    }

    private IEnumerator LandingDamageRoutine()
    {
        // 임시 원형 범위 표시 생성
        GameObject debugCircle = GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        // 위치를 바닥 바로 위로 설정
        debugCircle.transform.position = new Vector3(transform.position.x, 1f, transform.position.z);

        // 크기 설정: 직경 = 2 * 반경, 두께는 0.1f 정도로 얇게
        float diameter = landDamageRadius * 2f;
        debugCircle.transform.localScale = new Vector3(diameter, 0.1f, diameter);

        // 충돌 비활성화 (범위 표시용이므로)
        Collider col = debugCircle.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // 반투명 빨간색 머티리얼 설정
        Renderer rend = debugCircle.GetComponent<Renderer>();
        if (debugCircleMaterial != null)
        {
            rend.material = debugCircleMaterial; // 인스펙터에서 할당한 머티리얼 사용
                                                 // 색상 어둡게 적용 (기존 색상 대비 50% 어둡게)
            Color baseColor = rend.material.color;
            rend.material.color = baseColor * 0.5f;
        }
        else
        {
            // 기존 fallback
            rend.material = new Material(Shader.Find("Standard"));
            rend.material.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            rend.material.SetFloat("_Mode", 3); // Transparent
            rend.material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            rend.material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            rend.material.SetInt("_ZWrite", 0);
            rend.material.DisableKeyword("_ALPHATEST_ON");
            rend.material.EnableKeyword("_ALPHABLEND_ON");
            rend.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            rend.material.renderQueue = 3000;
        }

        // 착지 시 데미지 처리
        DealLandingDamage();

        // 0.5초간 범위 표시 유지
        yield return new WaitForSeconds(0.5f);

        Destroy(debugCircle);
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
                    //Debug.Log("광역 착지 데미지: " + landDamageAmount);
                }
            }
        }
    }

    // 애니메이션 이벤트: Scream 종료
    public void AnimEvent_ScreamEnd()
    {
        //Debug.Log("애니메이션 이벤트: Scream 종료");
        screamEnded = true;

    }

    // 애니메이션 이벤트: TakeOff 종료
    public void AnimEvent_TakeOffEnd()
    {
        //Debug.Log("애니메이션 이벤트: TakeOff 종료");
        takeOffEnded = true;
    }

    // 애니메이션 이벤트: Land 종료
    public void AnimEvent_LandEnd()
    {
        //Debug.Log("애니메이션 이벤트: Land 종료");
        landEnded = true;
    }

    // 디버그용 Gizmo 표시
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
        Gizmos.DrawWireSphere(transform.position, landDamageRadius);
    }
}
