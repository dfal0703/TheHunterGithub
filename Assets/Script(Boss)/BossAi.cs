using UnityEngine;
using System.Collections;

public class BossAi : MonoBehaviour
{
    public Transform player;
    private BossDash bossDash;
    private BossBasicAttack bossBasicAttack;

    public float rotationDuration = 0.6f;           // 회전 시간
    public float waitBeforeStart = 4f;              // 시작 대기 시간
    public float waitAfterRotate = 0.1f;            // 회전 후 대기 시간
    public float waitAfterBasicAttack = 2f;         // 기본 공격 후 대기 시간
    public float waitAfterDash = 4f;                // 돌진 후 대기 시간

    private bool isAttacking = false;
    private int basicAttackCount = 0;

    private void Awake()
    {
        // 플레이어 찾기
        GameObject root = GameObject.Find("Player");
        if (root != null)
        {
            Transform dummy = root.transform.Find("HumanM_Dummy_Red - Greatsword");
            if (dummy != null)
                player = dummy;
        }

        // 컴포넌트 연결
        bossDash = GetComponent<BossDash>();
        if (bossDash == null)
            Debug.LogError("BossDash 컴포넌트를 찾을 수 없습니다.");
        else
            bossDash.onDashEnd = OnDashEnd;

        bossBasicAttack = GetComponent<BossBasicAttack>();
        if (bossBasicAttack == null)
            Debug.LogError("BossBasicAttack 컴포넌트를 찾을 수 없습니다.");
        else
            bossBasicAttack.onAttackEnd = OnBasicAttackEnd;
    }

    private void Start()
    {
        StartCoroutine(AttackLoop());
    }

    private IEnumerator AttackLoop()
    {
        // 1. 시작 대기
        yield return new WaitForSeconds(waitBeforeStart);

        // 2. 회전
        yield return StartCoroutine(SmoothRotateToPlayer());

        // 3. 회전 후 짧은 대기
        yield return new WaitForSeconds(waitAfterRotate);

        // 4. 돌진
        Debug.Log("정상 돌진 실행");
        isAttacking = true;
        bossDash.TriggerDashFromAI();
        yield return new WaitUntil(() => !isAttacking);
        yield return new WaitForSeconds(waitAfterDash);


        while (true)
        {
            // 5. 짧은 대기
            yield return new WaitForSeconds(waitAfterRotate);
            // 6. 회전
            yield return StartCoroutine(SmoothRotateToPlayer());

            // 7. 3초 대기하며 조건 검사
            float timer = 3f;
            while (timer > 0f)
            {
                timer -= Time.deltaTime;

                // 플레이어 존재 여부
                if (player == null)
                    break;

                Vector3 toPlayer = player.position - transform.position;
                float distance = toPlayer.magnitude;
                float angle = Vector3.Angle(transform.forward, toPlayer);

                // 기본 공격 조건: 거리 6.2m 이내 & 시야 50도 이내
                if (distance <= 6.2f && angle <= 60f)
                {
                    Debug.Log("기본 공격 실행");
                    isAttacking = true;
                    basicAttackCount++;
                    bossBasicAttack.TriggerBasicAttack();
                    yield return new WaitUntil(() => !isAttacking);
                    yield return new WaitForSeconds(waitAfterBasicAttack);

                    // 3회 공격 시 강제 돌진
                    if (basicAttackCount >= 3)
                    {
                        Debug.Log("기본 공격 3회 → 강제 돌진");
                        yield return StartCoroutine(SmoothRotateToPlayer());
                        yield return new WaitForSeconds(waitAfterRotate);

                        isAttacking = true;
                        bossDash.TriggerDashFromAI();
                        basicAttackCount = 0;
                        yield return new WaitUntil(() => !isAttacking);
                        yield return new WaitForSeconds(waitAfterDash);
                    }

                    break;
                }

                // 20미터 이상일 경우 강제 돌진
                if (distance >= 20f)
                {
                    Debug.Log("20미터 이상 거리 → 강제 돌진");
                    yield return StartCoroutine(SmoothRotateToPlayer());
                    yield return new WaitForSeconds(waitAfterRotate);

                    isAttacking = true;
                    bossDash.TriggerDashFromAI();
                    yield return new WaitUntil(() => !isAttacking);
                    yield return new WaitForSeconds(waitAfterDash);
                    break;
                }

                // 8. 회전
                yield return StartCoroutine(SmoothRotateToPlayer());

                // 9. 회전 후 짧은 대기
                yield return new WaitForSeconds(waitAfterRotate);

                // 10. 돌진
                Debug.Log("정상 돌진 실행");
                isAttacking = true;
                bossDash.TriggerDashFromAI();
                yield return new WaitUntil(() => !isAttacking);
                yield return new WaitForSeconds(waitAfterDash);

                yield return null;
            }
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
        Animator animator = GetComponent<Animator>();
        animator.SetFloat("Speed", 0.5f);  // walk 애니메이션 실행

        while (t < rotationDuration)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(startRot, targetRot, t / rotationDuration);
            yield return null;
        }

        animator.SetFloat("Speed", 0f); // Idle 복귀
        transform.rotation = targetRot;
    }

    private void OnDashEnd()
    {
        isAttacking = false;
        Debug.Log("돌진 종료");
    }

    private void OnBasicAttackEnd()
    {
        isAttacking = false;
        Debug.Log("기본 공격 종료");
    }
}
