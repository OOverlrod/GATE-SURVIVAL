using UnityEngine;

namespace Seokmin.BT
{
    public class DebugLogNode : ActionNode
    {
        // 인공지능이 이 노드에 도달하면 콘솔창에 띄울 메시지
        public string message = "비헤이비어 트리 테스트";

        // ★ [추상 함수 구현] 부모 클래스의 의무를 다하기 위해 OnUpdate를 추가합니다.
        protected override NodeState OnUpdate()
        {
            // 1. 유니티 콘솔창에 우리가 지정한 메시지를 출력합니다.
            Debug.Log($"[BehaviorTree] {message}");

            // 2. 행동을 성공적으로 수행했으므로 Success 상태를 리턴합니다.
            // (만약 NodeState 내부에 Success가 없고 Success 대신 다른 명칭을 쓰신다면 그에 맞게 변경해 주세요. 
            // 예: NodeState.Success 또는 가지고 계신 상태 변수)
            return NodeState.Success;
        }
    }
}