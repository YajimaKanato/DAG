using System;
using System.Collections.Generic;
using DAG.Core;
using DAG.Definition;
using DAG.Dictionary;

namespace DAG.Typing
{
    /// <summary>お題と変換辞書からグラフを作り、キーを1打ずつ判定する</summary>
    public sealed class TypingDAG
    {
        readonly DAGSearch<char, string, int> _search;
        bool _completed;

        public TypingDAG(string answer, IConversionDictionary<string, string> dictionary)
        {
            ArgumentException.ThrowIfNullOrEmpty(answer);
            ArgumentNullException.ThrowIfNull(dictionary);

            // お題の先頭、各文字の境界、末尾にノードを置く
            var nodes = new DAGNode<string>[answer.Length + 1];
            for (int index = 0; index < nodes.Length; index++)
                nodes[index] = new DAGNode<string>();

            var endNode = nodes[^1];

            // 末尾から作ると、最後まで進める区間だけを候補として残せる
            for (int from = answer.Length - 1; from >= 0; from--)
            {
                for (int to = from + 1; to < nodes.Length; to++)
                {
                    if (nodes[to] != endNode && nodes[to].Edges.Count == 0)
                        continue;

                    if (!dictionary.TryGetCandidate(answer[from..to], out var candidates))
                        continue;

                    // 同じ区間のローマ字候補を1本のエッジにまとめる
                    var conditions = new List<Condition<string>>();
                    foreach (var candidate in candidates)
                    {
                        if (!string.IsNullOrEmpty(candidate))
                            conditions.Add(new Condition<string>(candidate));
                    }

                    if (conditions.Count > 0)
                        nodes[from].AddEdge(new DAGEdge<string>(nodes[to], conditions));
                }
            }

            if (nodes[0].Edges.Count == 0)
                throw new ArgumentException("変換辞書で入力できないお題です", nameof(answer));

            _search = new DAGSearch<char, string, int>(nodes[0], endNode, 0, MatchKey);
        }

        public SearchResult Input(char key)
        {
            if (_completed)
                return SearchResult.Completed;

            var result = _search.Search(key);
            _completed = result == SearchResult.Completed;
            return result;
        }

        static (ConditionResult, int) MatchKey(string candidate, int index, char key)
        {
            if (candidate[index] != key)
                return (ConditionResult.NoMatch, index);

            // 候補の最後の文字まで一致したらエッジを通過する
            int nextIndex = index + 1;
            if (nextIndex == candidate.Length)
                return (ConditionResult.Match, nextIndex);

            return (ConditionResult.PartialMatch, nextIndex);
        }
    }
}
