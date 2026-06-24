using UnityEngine;
using UnityEngine.UIElements;

namespace Seokmin.BT
{
    public class AttackNode : ActionNode
    {
        protected override NodeState OnUpdate()
        {
            if (controller.fsmController.currentState == EnemyState.Die)
                return NodeState.Fail;

            if (controller?.fsmController == null || controller.targetScanner.moveTarget == null)
                return NodeState.Fail;

            // 1. 공격 범위 체크 (실패하면 바로 다음 노드인 ChaseNode로 넘어감)
            float dist = controller.fsmController.GetDistanceToTargetSurface();
            if (dist > controller.fsmController.attackRange) return NodeState.Fail;

            // 2. 쿨타임 체크 (Running을 반환하여 쿨타임 동안 공격을 기다림)
            if (Time.time < controller.fsmController.lastAttackTime + controller.fsmController.attackCooldown)
            {
                return NodeState.Running;
            }

            // 3. 공격 실행
            controller.fsmController.ChangeState(EnemyState.Attack);
            controller.fsmController.HandleAttack();

            // 4. 애니메이션 복귀 요청
            controller.fsmController.StartAttackReset(0.5f);
            return NodeState.Success;
        }
    }
}