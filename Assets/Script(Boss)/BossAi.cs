using UnityEngine;
using System.Collections;

public class BossAi : MonoBehaviour
{
    public Transform player;
    private BossDash bossDash;
    private BossBasicAttack bossBasicAttack;

    public float rotationDuration = 0.6f;        // 부드러운 회전 시간 (1초로 증가)
    public float waitBeforeRotate = 4f;        // 초기 대기 시간 (Idle)
    public float waitAfterRotate = 0.1f;       // 회전 후 대기 시간
    public float waitAfterDash = 4f;           // 돌진 후 대기 시간
    public float waitAfterBasicAttack = 2f;    // 기본 공격 후 대기 시간

    private bool isAttacking = false;           // 공격 중인지 상태 플래그
    private Animator animator;

    private void Awake()
    {
        // 플레이어 Transform 찾기 (자식 객체 경로 맞춤)
        GameObject root = GameObject.Find("Player");
        if (root != null)
        {
            Transform dummy = root.transform.Find("HumanM_Dummy_Red - Greatsword");
            if (dummy != null)
                player = dummy;
        }

        // BossDash 컴포넌트 연결 및 콜백 등록
        bossDash = GetComponent<BossDash>();
        if (bossDash == null)
            Debug.LogError("BossDash 컴포넌트를 찾을 수 없습니다.");
        else
            bossDash.onDashEnd = OnDashEnd;

        // BossBasicAttack 컴포넌트 연결 및 콜백 등록
        bossBasicAttack = GetComponent<BossBasicAttack>();
        if (bossBasicAttack == null)
            Debug.LogError("BossBasicAttack 컴포넌트를 찾을 수 없습니다.");
        else
            bossBasicAttack.onAttackEnd = OnBasicAttackEnd;

        // Animator 컴포넌트 가져오기
        animator = GetComponent<Animator>();
        if (animator == null)
            Debug.LogError("Animator 컴포넌트를 찾을 수 없습니다.");
    }

    private void Start()
    {
        // 1~4번 로직은 while 루프 밖에서 실행
        StartCoroutine(InitialSequence());

        // 이후 상태를 무한 루프로 실행
        StartCoroutine(BossAttackLoop());

        // 1초마다 플레이어 거리 로그 출력
        StartCoroutine(LogDistanceToPlayer());
    }

    // 1~4번 순서: 4초 대기 → 회전 → 0.1초 대기 → 돌진 (Defend->Dash)
    private IEnumerator InitialSequence()
    {
        yield return new WaitForSeconds(waitBeforeRotate);   // 4초 대기

        yield return StartCoroutine(SmoothRotateToPlayer()); // 회전 (1초, walk 애니메이션 포함)

        yield return new WaitForSeconds(waitAfterRotate);    // 0.1초 대기

        // 돌진 준비 및 시작
        Debug.Log("Initial 돌진 준비 및 시작");
        isAttacking = true;
        bossDash.TriggerDashFromAI();  // Defend 애니메이션 및 돌진 실행

        // 돌진 종료 대기
        yield return new WaitUntil(() => isAttacking == false);
    }

    // 메인 공격 루프 (5~12번 로직)
    private IEnumerator BossAttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f); // 1초 간격으로 조건 체크

            if (player == null)
            {
                Debug.LogWarning("플레이어가 없습니다.");
                yield break;
            }

            float distance = Vector3.Distance(transform.position, player.position);

            // 3초 대기 전에 회전, 0.1초 대기 포함 (5~7번)
            animator.SetFloat("Speed", 0f); // Idle 상태 유지
            yield return new WaitForSeconds(3f); // 3초 대기 중 조건 검사

            // 조건 검사 전 회전 (8번에 해당하기 때문에 루프 내에서 따로 처리)
            yield return StartCoroutine(SmoothRotateToPlayer()); // 회전 (1초, walk 애니메이션 포함)

            yield return new WaitForSeconds(waitAfterRotate); // 0.1초 대기

            // 3초 대기 중 조건 검사
            Vector3 toPlayer = (player.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, toPlayer);

            // 기본 공격 조건: 거리 6.2m 이내 & 시야 각도 55도 이내
            if (distance <= 6.2f && angle <= 55f)
            {
                Debug.Log("기본 공격 조건 만족 - 실행");
                isAttacking = true;
                bossBasicAttack.TriggerBasicAttack();

                yield return new WaitForSeconds(waitAfterBasicAttack); // 기본 공격 후 2초 대기
                continue;  // 루프 다시 시작 (회전 후 대기)
            }

            // 강제 돌진 조건: 거리 20m 이상
            if (distance >= 20f)
            {
                Debug.Log("강제 돌진 조건 만족 - 실행");
                isAttacking = true;

                // 강제 돌진 전 회전 (이미 회전했으므로 바로 Defend 실행 가능)
                bossDash.TriggerDashFromAI();

                yield return new WaitUntil(() => isAttacking == false);  // 돌진 종료 대기
                yield return new WaitForSeconds(waitAfterDash);           // 돌진 후 대기 4초
                continue;
            }

            // 정상 돌진 (9~11번)
            Debug.Log("정상 돌진 실행");
            isAttacking = true;

            // 회전 (9번)
            yield return StartCoroutine(SmoothRotateToPlayer());

            yield return new WaitForSeconds(waitAfterRotate); // 0.1초 대기 (10번)

            // 돌진 실행 (11번)
            bossDash.TriggerDashFromAI();

            yield return new WaitUntil(() => isAttacking == false); // 돌진 종료 대기

            // 루프 처음으로 (12번)
        }
    }

    // 부드럽게 플레이어 방향으로 회전 (1초 동안 walk 애니메이션 재생)
    private IEnumerator SmoothRotateToPlayer()
    {
        if (player == null) yield break;

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;

        if (direction == Vector3.zero) yield break;

        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.LookRotation(direction);

        float t = 0f;

        // 회전 시작 시 walk 애니메이션 재생
        animator.SetFloat("Speed", 1f);

        while (t < rotationDuration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t / rotationDuration);
            yield return null;
        }

        transform.rotation = targetRot;

        // 회전 종료 후 idle 상태로 변경
        animator.SetFloat("Speed", 0f);
    }

    // 돌진 종료 시 콜백
    public void OnDashEnd()
    {
        Debug.Log("돌진 종료");
        isAttacking = false;
    }

    // 기본 공격 종료 시 콜백
    public void OnBasicAttackEnd()
    {
        Debug.Log("기본 공격 종료");
        isAttacking = false;
    }

    // 1초마다 플레이어와 거리 로그 출력 (디버깅용)
    private IEnumerator LogDistanceToPlayer()
    {
        while (true)
        {
            if (player != null)
            {
                float dist = Vector3.Distance(transform.position, player.position);
                Debug.Log($"플레이어와 거리: {dist:F2} 미터");
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
