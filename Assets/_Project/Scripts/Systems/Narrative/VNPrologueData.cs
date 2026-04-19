using System;
using System.Collections.Generic;
using UnityEngine;

namespace HorrorGame.Narrative
{
    [CreateAssetMenu(fileName = "VNPrologueData", menuName = "Horror Game/Narrative/VN Prologue Data")]
    public class VNPrologueData : ScriptableObject
    {
        [SerializeField] private string startNodeId = "start";
        [SerializeField] private List<VNNode> nodes = new();

        public string StartNodeId => startNodeId;
        public IReadOnlyList<VNNode> Nodes => nodes;
    }

    [Serializable]
    public class VNNode
    {
        [Tooltip("Unique ID used for links between nodes.")]
        public string id;

        public string speaker;

        [TextArea(3, 10)]
        public string text;

        [Tooltip("Optional image shown behind dialogue panel.")]
        public Sprite background;

        [Tooltip("Optional one-shot voice/audio cue for this node.")]
        public AudioClip voice;

        [Tooltip("If choices are empty, continue goes to nextNodeId.")]
        public string nextNodeId;

        [Tooltip("If true and there are no choices, the controller finishes the prologue here.")]
        public bool isEndingNode;

        [Tooltip("Optional override scene loaded when ending node is reached.")]
        public string endingSceneName;

        public List<VNChoice> choices = new();
    }

    [Serializable]
    public class VNChoice
    {
        [TextArea(1, 2)]
        public string text;

        [Tooltip("Node ID to jump to when this choice is picked.")]
        public string nextNodeId;
    }
}
