using UnityEngine;

public class DamageAnimationBehaviour : StateMachineBehaviour
{
    // 피격 애니메이션 상태에 진입할 때 호출
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // PlayerDamaged 컴포넌트 가져오기
        PlayerDamaged damaged = animator.GetComponent<PlayerDamaged>();
        if (damaged != null)
        {
            damaged.OnDamageAnimationStart(); // isDamaged = true 및 기타 처리
        }
    }

    // 피격 애니메이션 상태에서 나갈 때 호출
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // PlayerDamaged 컴포넌트 가져오기
        PlayerDamaged damaged = animator.GetComponent<PlayerDamaged>();
        if (damaged != null)
        {
            damaged.OnDamageAnimationEnd(); // isDamaged = false 및 기타 처리
        }
    }
}
