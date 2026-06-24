using UnityEngine;

namespace Seokmin.BT
{
    public class PlayerCheckNode : ActionNode
    {
        protected override NodeState OnUpdate()
        {
            // scanner의 정보를 활용하는 것이 훨씬 정확합니다.
            if (controller?.targetScanner == null) return NodeState.Fail;

            if (controller.targetScanner.moveTarget == null) return NodeState.Fail;

            // 거리는 FSM의 거리 계산 로직을 그대로 재사용하는 것이 일관성 있습니다.
            // (이전에 만든 GetDistanceToTargetSurface를 fsmController에 public으로 노출하세요)
            float dist = controller.fsmController.GetDistanceToTargetSurface();

            // 공격 범위 내라면 Success!
            return dist <= controller.fsmController.attackRange ? NodeState.Success : NodeState.Fail;
        }
    }
}