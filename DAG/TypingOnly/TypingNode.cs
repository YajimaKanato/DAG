using System;
using System.Collections.Generic;

namespace DAG.TypingOnly
{
    /// <summary>お題の文字境界を表すノード</summary>
    internal sealed class TypingNode
    {
        private readonly string _kanaPrefix;
        private readonly List<TypingEdge> _edges = new();

        /// <summary>このノードまでに確定したかな</summary>
        public string KanaPrefix => _kanaPrefix;

        /// <summary>この位置から出ていくエッジ群</summary>
        public IReadOnlyList<TypingEdge> Edges => _edges;

        public TypingNode(string kanaPrefix)
        {
            _kanaPrefix = kanaPrefix ?? throw new ArgumentNullException(nameof(kanaPrefix));
        }

        /// <summary>このノードから出るエッジを追加する</summary>
        /// <param name="edge">追加するエッジ</param>
        public void AddEdge(TypingEdge edge)
        {
            ArgumentNullException.ThrowIfNull(edge);
            _edges.Add(edge);
        }
    }
}
