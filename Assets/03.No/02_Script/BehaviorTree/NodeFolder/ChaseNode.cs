using UnityEngine;

namespace Seokmin.BT
{
    public class ChaseNode : ActionNode
    {
        protected override NodeState OnUpdate()
        {
            if (controller?.targetScanner?.moveTarget == null) return NodeState.Fail;

            controller.fsmController.ChangeState(EnemyState.Chase);
            controller.fsmController.UpdateChaseDestination(false);

            return NodeState.Success;
        }
    }
}