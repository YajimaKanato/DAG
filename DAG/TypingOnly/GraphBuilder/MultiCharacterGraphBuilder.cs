using System;
using System.Collections.Generic;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>かなの境界の間を、複数文字の候補を持つエッジでつなぐ</summary>
    public sealed class MultiCharacterGraphBuilder : ITypingGraphBuilder
    {
        public (TypingNode StartNode, TypingNode EndNode) Build(
            string answer, IConversionDictionary<string, string> dictionary)
        {
            ArgumentException.ThrowIfNullOrEmpty(answer);
            ArgumentNullException.ThrowIfNull(dictionary);

            // 先頭、各文字の境界、末尾にノードを置く
            var nodes = new TypingNode[answer.Length + 1];
            for (int i = 0; i < nodes.Length; i++)
                nodes[i] = new TypingNode(answer[..i]);

            var endNode = nodes[^1];

            // 末尾側から作ることで、最後まで打てる区間だけをエッジにする
            for (int from = answer.Length - 1; from >= 0; from--)
            {
                for (int to = from + 1; to < nodes.Length; to++)
                {
                    var destination = nodes[to];
                    if (destination != endNode && destination.Edges.Count == 0)
                        continue;

                    // 二つのノードの間にあるかなで変換辞書を引く
                    if (!dictionary.TryGetCandidate(answer[from..to], out var candidates))
                        continue;

                    var spellings = new List<string>();
                    foreach (string candidate in candidates)
                    {
                        if (!string.IsNullOrEmpty(candidate))
                            spellings.Add(candidate);
                    }

                    if (spellings.Count > 0)
                        nodes[from].AddEdge(new TypingEdge(destination, spellings));
                }
            }

            if (nodes[0].Edges.Count == 0)
                throw new ArgumentException("変換辞書で入力できないお題です", nameof(answer));

            return (nodes[0], endNode);
        }
    }
}
