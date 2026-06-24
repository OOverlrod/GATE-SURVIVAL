using UnityEngine;

namespace Seokmin.BT
{
    public class PatrolNode : ActionNode
    {
        protected override NodeState OnUpdate()
        {
            // 1. 타겟이 있으면 Patrol을 안 함 (공격/추격 노드에게 우선권 양보)
            if (controller.targetScanner.moveTarget != null) return NodeState.Fail;

            // 2. 패트롤 로직 실행
            controller.fsmController.ChangeState(EnemyState.Patrol);
            controller.fsmController.HandlePatrol(); // FSM의 기존 Patrol 로직 재사용

            return NodeState.Success;
        }
    }
}