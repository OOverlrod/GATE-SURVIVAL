using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace Seokmin.BT.Editor
{
    public class NodeView : UnityEditor.Experimental.GraphView.Node
    {
        public Node nodeData;

        // ★ 포트들을 나중에 선 연결 데이터 처리할 때 쉽게 찾을 수 있도록 변수로 뺍니다.
        public Port inputPort;
        public Port outputPort;

        public NodeView(Node nodeData)
        {
            this.nodeData = nodeData;
            this.title = nodeData.name;

            SetPosition(new Rect(nodeData.position, new Vector2(100, 150)));

            // 컨테이너 정렬 교정
            topContainer.style.flexDirection = FlexDirection.Column;
            inputContainer.style.flexDirection = FlexDirection.Column;
            outputContainer.style.flexDirection = FlexDirection.Column;

            // 포트 자동 생성 로직 실행
            CreateInPort();
            CreateOutPort();
        }

        public override void SetPosition(Rect newPos)
        {
            base.SetPosition(newPos);

            // 1. UI 상자의 바뀐 좌표(x, y)를 실제 ScriptableObject 데이터에 실시간으로 기록합니다.
            if (nodeData != null)
            {
                nodeData.position = newPos.position;

                // 2. 데이터가 변경되었으니 이 에셋을 세이브하라고 유니티에게 알려줍니다.
                EditorUtility.SetDirty(nodeData);
            }
        }

        // 1. 위쪽 구멍(Input) 생성 규칙
        private void CreateInPort()
        {
            // RootNode는 트리의 시작점이므로 부모가 있을 수 없습니다. 즉, In 포트가 필요 없습니다!
            if (nodeData is RootNode) return;

            // 그 외의 모든 노드(Composite, Action)는 위쪽 구멍이 뚫립니다.
            inputPort = Port.Create<Edge>(Orientation.Vertical, Direction.Input, Port.Capacity.Single, typeof(bool));
            if (inputPort != null)
            {
                inputPort.portName = "In";
                inputContainer.Add(inputPort);
            }
        }

        // 2. 아래쪽 구멍(Output) 생성 규칙
        private void CreateOutPort()
        {
            // ActionNode는 말단 행동 노드이므로 자식을 가질 수 없습니다. 즉, Out 포트가 필요 없습니다!
            if (nodeData is ActionNode) return;

            if (nodeData is RootNode)
            {
                // RootNode는 자식을 딱 '하나'만 가질 수 있으므로 Capacity를 Single로 제한합니다!
                outputPort = Port.Create<Edge>(Orientation.Vertical, Direction.Output, Port.Capacity.Single, typeof(bool));
            }
            else if (nodeData is CompositeNode)
            {
                // CompositeNode(Selector, Sequence)는 자식을 여러 개 가질 수 있으므로 Multi로 뚫습니다.
                outputPort = Port.Create<Edge>(Orientation.Vertical, Direction.Output, Port.Capacity.Multi, typeof(bool));
            }

            if (outputPort != null)
            {
                outputPort.portName = "Out";
                outputContainer.Add(outputPort);
            }
        }
    }
}