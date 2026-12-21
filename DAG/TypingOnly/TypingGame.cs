using System;
using System.Collections.Generic;
using DAG.Core;
using DAG.Definition;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>変換辞書からタイピング用のDAGを作り、キーを1打ずつ判定する</summary>
    public sealed class TypingGame
    {
        private readonly TypingSearch _search;

        /// <summary>お題の文字境界と変換辞書から、判定に使うDAGを作る</summary>
        /// <param name="answer">お題のかな文字列</param>
        /// <param name="dictionary">かなの区間からローマ字候補を取得する辞書</param>
        public TypingGame(string answer, IConversionDictionary<string, string> dictionary)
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

                    var spellings = new List<Condition<string>>();
                    foreach (string candidate in candidates)
                    {
                        if (!string.IsNullOrEmpty(candidate))
                            spellings.Add(new Condition<string>(candidate));
                    }

                    if (spellings.Count > 0)
                        nodes[from].AddEdge(new TypingEdge(destination, spellings));
                }
            }

            if (nodes[0].Edges.Count == 0)
                throw new ArgumentException("変換辞書で入力できないお題です", nameof(answer));

            _search = new TypingSearch(nodes[0], endNode);
        }

        /// <summary>最後にエッジを通過したときの到達かな</summary>
        public string ReachedKanaPrefix => _search.ReachedKanaPrefix;

        /// <summary>押されたキーを探索に渡し、入力結果を返す</summary>
        /// <param name="key">今回押されたキー</param>
        /// <returns>入力ミス、受理、または入力完了</returns>
        public SearchResult Input(char key) => _search.Input(key);
    }
}
