using System.Collections.Generic;

namespace DAG.TypingOnly
{
    /// <summary>お題の文字境界を表すノード</summary>
    internal sealed class TypingNode
    {
        /// <summary>このノードまでに確定したかな</summary>
        public string KanaPrefix { get; }

        public TypingNode(string kanaPrefix)
        {
            KanaPrefix = kanaPrefix;
        }

        /// <summary>この位置から出ていくエッジ群</summary>
        public List<TypingEdge> Edges { get; } = new();
    }

    /// <summary>到着ノードと、その区間を打てるローマ字候補を持つエッジ</summary>
    internal sealed class TypingEdge
    {
        /// <summary>候補を打ち切ったときに到着するノード</summary>
        public TypingNode Destination { get; }
        /// <summary>このエッジを通過できるローマ字候補の一覧</summary>
        public IReadOnlyList<string> Candidates { get; }

        /// <summary>到着先とローマ字候補を指定してエッジを作る</summary>
        /// <param name="destination">エッジの到着ノード</param>
        /// <param name="candidates">この区間に対応するローマ字候補</param>
        public TypingEdge(TypingNode destination, IReadOnlyList<string> candidates)
        {
            Destination = destination;
            Candidates = candidates;
        }
    }
}
