using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Seokmin.BT.Editor
{
    public class BehaviorTreeEditor : EditorWindow
    {
        private BehaviorTree tree;
        private BehaviorTreeGraphView graphView;

        [MenuItem("Seokmin/Behavior Tree Editor")]
        public static void OpenWindow()
        {
            BehaviorTreeEditor wnd = GetWindow<BehaviorTreeEditor>();
            wnd.titleContent = new GUIContent("BT Editor");
        }

        [UnityEditor.Callbacks.OnOpenAsset(1)]
        public static bool OnOpenAsset(int instanceID, int line)
        {
            BehaviorTree targetTree = Selection.activeObject as BehaviorTree;

            if (targetTree != null)
            {
                BehaviorTreeEditor wnd = GetWindow<BehaviorTreeEditor>();
                wnd.titleContent = new GUIContent("BT Editor");
                wnd.SelectTree(targetTree);
                return true;
            }

            return false;
        }

        public void CreateGUI()
        {
            VisualElement root = rootVisualElement;

            graphView = new BehaviorTreeGraphView();
            root.Add(graphView);

            if (tree != null)
            {
                SelectTree(tree);
            }
        }

        public void SelectTree(BehaviorTree targetTree)
        {
            this.tree = targetTree;

            if (graphView != null)
            {
                graphView.PopulateView(tree);
            }
        }
    }
}