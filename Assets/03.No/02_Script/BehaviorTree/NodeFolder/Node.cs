using System.Collections.Generic;
using UnityEngine;

namespace Seokmin.BT
{
    public abstract class Node : ScriptableObject
    {
        [HideInInspector] public NodeState nodeState;
        [HideInInspector] public string guid;
        [HideInInspector] public Vector2 position;
        [HideInInspector] public AIController controller;

        [HideInInspector] public List<Node> children = new List<Node>();

        public NodeState UpdateNode(AIController _controller)
        {
            this.controller = _controller;
            nodeState = OnUpdate();
            return nodeState;
        }

        protected abstract NodeState OnUpdate();
    }
}