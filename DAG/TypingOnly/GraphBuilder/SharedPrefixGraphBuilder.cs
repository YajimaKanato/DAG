using System;
using System.Collections.Generic;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>同じ先頭部分を持つローマ字候補の経路を共有する</summary>
    public sealed class SharedPrefixGraphBuilder : ITypingGraphBuilder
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
            // 開始ノードと入力キーから次に進めるノードを対応させた辞書
            var intermediateNodes = new Dictionary<(TypingNode From, char Key), TypingNode>();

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
                        // 同じ先頭部分を共有しながら候補のパスを追加
                        if (!string.IsNullOrEmpty(candidate))
                            AddCandidatePath(nodes[from], destination, candidate, intermediateNodes);
                    }
                }
            }

            if (nodes[0].Edges.Count == 0)
                throw new ArgumentException("変換辞書で入力できないお題です", nameof(answer));

            return (nodes[0], endNode);
        }

        /// <summary>
        /// 共通部分を持つエッジを共有してパスを追加するメソッド
        /// </summary>
        /// <param name="source">パスを追加する始めのノード</param>
        /// <param name="destination">パスを追加する終わりのノード</param>
        /// <param name="candidate">候補の文字列</param>
        /// <param name="intermediateNodes">共通部分を保存する辞書</param>
        void AddCandidatePath(TypingNode source,
            TypingNode destination,
            string candidate,
            Dictionary<(TypingNode From, char Key), TypingNode> intermediateNodes)
        {
            // エッジを追加するノード
            var current = source;

            // 最後の1文字を残して、途中ノードを共有する
            for (int i = 0; i < candidate.Length - 1; i++)
            {
                // 分岐点
                char key = candidate[i];
                var transition = (current, key);

                // 共通部分がなければ新たな分岐として登録
                if (!intermediateNodes.TryGetValue(transition, out var next))
                {
                    next = new TypingNode(source.KanaPrefix);
                    current.AddEdge(new TypingEdge(next, new[] { key.ToString() }));
                    intermediateNodes.Add(transition, next);
                }

                current = next;
            }

            // 最後のキーで、対応するかなの境界に進む
            current.AddEdge(new TypingEdge(destination, new[] { candidate[^1].ToString() }));
        }
    }
}
