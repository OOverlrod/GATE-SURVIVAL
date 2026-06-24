using UnityEngine;

namespace Seokmin.BT
{
    public class SequenceNode : CompositeNode
    {
        // 행동순서 제어기
        protected override NodeState OnUpdate()
        {
            foreach (var child in children)
            {
                if (child == null) continue;

                // ★ 자식에게 controller를 전달합니다!
                NodeState childState = child.UpdateNode(this.controller);

                if (childState == NodeState.Fail || childState == NodeState.Running)
                {
                    return childState;
                }
            }
            return NodeState.Success;
        }
    }
}