using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.GraphView;

namespace Seokmin.BT.Editor
{
    public class BehaviorTreeGraphView : GraphView
    {
        private BehaviorTree currentTree;

        public BehaviorTreeGraphView()
        {
            var grid = new GridBackground();
            Insert(0, grid);
            grid.StretchToParentSize();

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            this.AddManipulator(new FreehandSelector());

            style.flexGrow = 1;

            RegisterCallback<ContextualMenuPopulateEvent>(OnContextualMenuPopulate);
            graphViewChanged = OnGraphViewChanged;
        }

        private void OnContextualMenuPopulate(ContextualMenuPopulateEvent evt)
        {
            if (currentTree == null) return;

            Vector2 mousePos = evt.localMousePosition;

            evt.menu.AppendAction("Create Node/Root", (action) => {
                CreateNode(typeof(RootNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Composite/Selector", (action) => {
                CreateNode(typeof(SelectorNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Composite/Sequence", (action) => {
                CreateNode(typeof(SequenceNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Action/DebugLog", (action) => {
                CreateNode(typeof(DebugLogNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Action/PlayerCheck", (action) => {
                CreateNode(typeof(PlayerCheckNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Action/Attack", (action) => {
                CreateNode(typeof(AttackNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Action/Wait", (action) => {
                CreateNode(typeof(WaitNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Action/Chase", (action) => {
                CreateNode(typeof(ChaseNode), mousePos);
            });

            evt.menu.AppendAction("Create Node/Action/Patrol", (action) => {
                CreateNode(typeof(PatrolNode), mousePos);
            });
        }

        private void CreateNode(System.Type type, Vector2 pos)
        {
            if (currentTree == null) return;

            // 이미 존재하는지 타입 체크 (중복 방지)
            if (type == typeof(RootNode) && currentTree.nodes.Exists(n => n is RootNode)) return;

            // 데이터 생성
            Node nodeData = currentTree.CreateNode(type);
            nodeData.position = pos;

            // 상태 변경 기록 및 저장 (CreateNode 내에서 AddObjectToAsset이 호출됨)
            EditorUtility.SetDirty(currentTree);
            AssetDatabase.SaveAssets();

            DrawNodeUI(nodeData);
        }

        // ★ [복원 로직 보강] 모든 노드 형태를 지원하도록 갱신
        public void PopulateView(BehaviorTree targetTree)
        {
            this.currentTree = targetTree;
            DeleteElements(graphElements);

            if (targetTree == null) return;

            // 1. 노드 그리기
            foreach (var node in targetTree.nodes) DrawNodeUI(node);

            // 2. 선 다시 연결하기 (저장된 children 리스트를 참조)
            foreach (var parentNode in targetTree.nodes)
            {
                NodeView parentView = FindNodeView(parentNode);

                foreach (var childNode in parentNode.children)
                {
                    NodeView childView = FindNodeView(childNode);
                    if (parentView != null && childView != null)
                    {
                        // 선을 다시 생성해서 화면에 추가
                        Edge edge = parentView.outputPort.ConnectTo(childView.inputPort);
                        AddElement(edge);
                    }
                }
            }
        }

        private NodeView FindNodeView(Node nodeData)
        {
            NodeView foundView = null;
            graphElements.ForEach((element) =>
            {
                if (element is NodeView view && view.nodeData == nodeData)
                {
                    foundView = view;
                }
            });
            return foundView;
        }

        // ★ [다이어트 완료] 포트 중복 생성을 막고, NodeView가 자체 제작한 포트만 칠판에 올립니다.
        private void DrawNodeUI(Node nodeData)
        {
            NodeView nodeView = new NodeView(nodeData);
            AddElement(nodeView);
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            List<Port> compatiblePorts = new List<Port>();

            ports.ForEach((port) =>
            {
                if (startPort.node == port.node) return;
                if (startPort.direction == port.direction) return;

                compatiblePorts.Add(port);
            });

            return compatiblePorts;
        }

        // ★ [데이터 연동 보강] RootNode와 CompositeNode 구분 없이 부모-자식 관계를 맺도록 전면 수정
        private GraphViewChange OnGraphViewChanged(GraphViewChange graphViewChange)
        {
            // 1. 선을 새로 연결했을 때 (데이터 연동)
            if (graphViewChange.edgesToCreate != null)
            {
                foreach (Edge edge in graphViewChange.edgesToCreate)
                {
                    NodeView parentView = edge.output.node as NodeView;
                    NodeView childView = edge.input.node as NodeView;

                    if (parentView != null && childView != null)
                    {
                        // 부모 노드의 데이터 자식 리스트에 추가
                        if (!parentView.nodeData.children.Contains(childView.nodeData))
                        {
                            parentView.nodeData.children.Add(childView.nodeData);

                            // ★ 중요: 변경 사항을 저장해야 함
                            EditorUtility.SetDirty(parentView.nodeData);
                            AssetDatabase.SaveAssets();
                        }
                    }
                }
            }

            if (graphViewChange.elementsToRemove != null)
            {
                foreach (var element in graphViewChange.elementsToRemove)
                {
                    // Edge 삭제 로직
                    if (element is Edge edge)
                    {
                        // [안전장치] output이나 input이 null인지 반드시 체크
                        if (edge.output == null || edge.input == null) continue;

                        NodeView parentView = edge.output.node as NodeView;
                        NodeView childView = edge.input.node as NodeView;

                        if (parentView != null && childView != null)
                        {
                            parentView.nodeData.children.Remove(childView.nodeData);
                            EditorUtility.SetDirty(parentView.nodeData);
                        }
                    }

                    // Node 삭제 로직
                    if (element is NodeView nodeView)
                    {
                        // [안전장치] nodeView나 nodeData가 null인지 체크
                        if (nodeView == null || nodeView.nodeData == null || currentTree == null) continue;

                        // 1) 트리 리스트 제거
                        if (currentTree.nodes.Contains(nodeView.nodeData))
                        {
                            currentTree.nodes.Remove(nodeView.nodeData);
                        }

                        // 2) 부모 리스트에서 자식 연결 제거 (유령 노드 방지)
                        foreach (var parentNode in currentTree.nodes)
                        {
                            if (parentNode.children.Contains(nodeView.nodeData))
                            {
                                parentNode.children.Remove(nodeView.nodeData);
                                EditorUtility.SetDirty(parentNode);
                            }
                        }

                        // 3) 에셋 파일에서 삭제
                        AssetDatabase.RemoveObjectFromAsset(nodeView.nodeData);
                        EditorUtility.SetDirty(currentTree);
                    }
                }
                AssetDatabase.SaveAssets();
            }
            return graphViewChange;
        }
    }
}