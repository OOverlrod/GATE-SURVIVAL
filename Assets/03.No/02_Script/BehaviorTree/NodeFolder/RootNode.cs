using UnityEngine;

namespace Seokmin.BT
{
    public class RootNode : Node
    {
        // ★ [교정] 부모(Node)에 이미 children 리스트가 있으므로, 별도의 child 변수를 만들지 않고
        // children의 0번째 원소를 자식으로 취급하도록 프로퍼티로 깔끔하게 연결합니다.
        public Node child
        {
            get { return children.Count > 0 ? children[0] : null; }
            set
            {
                if (children.Count == 0) children.Add(value);
                else children[0] = value;
            }
        }

        // ★ [추상 함수 구현] 부모의 UpdateNode() 규칙에 맞춰 OnUpdate를 완성합니다.
        protected override NodeState OnUpdate()
        {
            if (child != null)
            {
                // ★ controller를 전달합니다!
                return child.UpdateNode(this.controller);
            }
            return NodeState.Fail;
        }
    }
}