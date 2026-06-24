using UnityEngine;

namespace Seokmin.BT
{
    // 우선순위 판별기
    public class SelectorNode : CompositeNode
    {
        protected override NodeState OnUpdate()
        {
            foreach (var child in children)
            {
                if (child == null) continue;

                // ★ 자식에게 controller를 전달합니다!
                NodeState childState = child.UpdateNode(this.controller);

                if (childState == NodeState.Success || childState == NodeState.Running)
                {
                    return childState;
                }
            }
            return NodeState.Fail;
        }
    }
}