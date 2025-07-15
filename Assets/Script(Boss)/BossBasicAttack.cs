using UnityEngine;

public class BossBasicAttack : MonoBehaviour
{
    private Animator animator;
    private bool isAttacking = false;

    public System.Action onAttackEnd;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void TriggerBasicAttack()
    {
        if (isAttacking) return;

        isAttacking = true;
        animator.SetTrigger("BasicAttack");
        Debug.Log("기본공격 시작");
    }

    // 애니메이션 이벤트에서 호출됨 (BasicAttack 마지막 프레임에 설정)
    public void OnBasicAttackHit()
    {
        Debug.Log("Boss basic attack hit check triggered.");
    }

    // 애니메이션 이벤트에서 호출됨
    public void OnBasicAttackEnd()
    {
        isAttacking = false;

        if (onAttackEnd != null)
            onAttackEnd.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isAttacking) return;

        if (other.CompareTag("Player"))
        {
            PlayerDamaged pd = other.GetComponent<PlayerDamaged>();
            if (pd == null) pd = other.GetComponentInParent<PlayerDamaged>();
            if (pd == null) pd = other.GetComponentInChildren<PlayerDamaged>();

            if (pd != null)
            {
                pd.TakeDamage(10);
                Debug.Log("기본공격 적중. 플레이어에게 10 데미지");
            }
        }
    }
}
