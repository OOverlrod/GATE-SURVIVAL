using UnityEngine;

namespace Seokmin.BT
{
    public class WaitNode : ActionNode
    {
        public float waitTime = 1.5f;
        private float startTime;

        protected override NodeState OnUpdate()
        {
            if (nodeState != NodeState.Running)
            {
                startTime = Time.time;
                return NodeState.Running;
            }

            if (Time.time - startTime >= waitTime)
            {
                return NodeState.Success;
            }

            return NodeState.Running;
        }
    }
}