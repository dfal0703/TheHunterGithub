using UnityEngine;

public class DamageAnimationBehaviour : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log(">> Damage 애니메이션 진입 성공");
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // animator를 통해 PlayerDamaged 컴포넌트를 가져옴
        PlayerDamaged damaged = animator.GetComponent<PlayerDamaged>();
        if (damaged != null)
        {
            damaged.OnDamageAnimationEnd();  // 올바른 함수 호출 방식
        }
    }
}