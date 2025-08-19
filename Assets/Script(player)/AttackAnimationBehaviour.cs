using UnityEngine;

public class AttackAnimationBehaviour : StateMachineBehaviour
{

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // 공격 애니메이션이 끝나면 IsAttacking 해제
        AnimatorManager animatorManager = animator.GetComponent<AnimatorManager>();
        if (animatorManager != null)
        {
            animatorManager.EndAttack(); // 안전하게 처리
            animatorManager.comboingEnd();
        }
    }
}