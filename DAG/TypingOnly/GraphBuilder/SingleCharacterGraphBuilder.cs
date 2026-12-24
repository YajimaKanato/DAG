using System;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>ローマ字候補を1キーずつのエッジに展開する</summary>
    public sealed class SingleCharacterGraphBuilder : ITypingGraphBuilder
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

                    foreach (string candidate in candidates)
                    {
                        // ノード間にローマ字ごとにパスを追加
                        if (!string.IsNullOrEmpty(candidate))
                            AddPath(nodes[from], destination, candidate);
                    }
                }
            }

            if (nodes[0].Edges.Count == 0)
                throw new ArgumentException("変換辞書で入力できないお題です", nameof(answer));

            return (nodes[0], endNode);
        }

        /// <summary>
        /// ローマ字に依存したパスをノード間に追加するメソッド
        /// </summary>
        /// <param name="from">パスを追加する始めのノード</param>
        /// <param name="to">パスを追加する終わりのノード</param>
        /// <param name="romaji">パスを決めるローマ字</param>
        void AddPath(TypingNode from, TypingNode to, string romaji)
        {
            // エッジを追加するノード
            var current = from;

            // 候補のローマ字１文字ずつに対してノードを置く
            for (int i = 0; i < romaji.Length; i++)
            {
                // 次のノード
                var next = i == romaji.Length - 1 ? to : new TypingNode(from.KanaPrefix);

                // エッジを追加
                current.AddEdge(new TypingEdge(next, new[] { romaji[i].ToString() }));

                // 次にエッジを追加するノードを更新
                current = next;
            }
        }
    }
}
