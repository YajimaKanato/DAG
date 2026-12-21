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

    /// <summary>到着ノードと、その区間を打てるローマ字候補を持つエッジ</summary>
    internal sealed class TypingEdge
    {
        private readonly TypingNode _destination;
        private readonly List<string> _candidates;

        /// <summary>候補を打ち切ったときに到着するノード</summary>
        public TypingNode Destination => _destination;

        /// <summary>このエッジを通過できるローマ字候補の一覧</summary>
        public IReadOnlyList<string> Candidates => _candidates;

        /// <summary>到着先とローマ字候補を指定してエッジを作る</summary>
        /// <param name="destination">エッジの到着ノード</param>
        /// <param name="candidates">この区間に対応するローマ字候補</param>
        public TypingEdge(TypingNode destination, IEnumerable<string> candidates)
        {
            _destination = destination ?? throw new ArgumentNullException(nameof(destination));
            ArgumentNullException.ThrowIfNull(candidates);
            _candidates = new(candidates);
        }
    }
}
