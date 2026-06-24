using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Seokmin.BT
{
    [CreateAssetMenu(fileName = "New Behavior Tree", menuName = "Seokmin/Behavior Tree")]
    public class BehaviorTree : ScriptableObject
    {
        [SerializeField] public List<Node> nodes = new List<Node>();
        [SerializeField] public Node rootNode;

        private void OnEnable()
        {
#if UNITY_EDITOR
            if (nodes.Count == 0 && !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(this)))
            {
                var assets = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(this));
                foreach (var asset in assets)
                {
                    if (asset is Node node && asset != this) nodes.Add(node);
                }
            }
#endif
            Setup();
        }

        public void Setup() => rootNode = nodes.Find(n => n is RootNode);

        public NodeState UpdateTree(AIController controller)
        {
            if (rootNode != null) return rootNode.UpdateNode(controller);
            return NodeState.Fail;
        }

        public Node CreateNode(System.Type type)
        {
            Node node = CreateInstance(type) as Node;
            node.name = type.Name;
            node.guid = System.Guid.NewGuid().ToString();
            nodes.Add(node);
#if UNITY_EDITOR
            AssetDatabase.AddObjectToAsset(node, this);
#endif
            return node;
        }

        public void DeleteNode(Node node)
        {
            nodes.Remove(node);
#if UNITY_EDITOR
            AssetDatabase.RemoveObjectFromAsset(node);
#endif
        }
    }
}