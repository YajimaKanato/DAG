using System.Collections.Generic;
using DAG.Core;
using DAG.Definition;

namespace DAG.TypingOnly
{
    /// <summary>キー入力に合わせてタイピング用DAGの探索候補を更新する</summary>
    internal sealed class TypingSearch
    {
        /// <summary>次のキーで照合する候補。同じエッジでも候補や照合位置が違えば個別に持つ</summary>
        /// <param name="Edge">照合中のローマ字候補が属するエッジ</param>
        /// <param name="Candidate">照合中のローマ字候補</param>
        /// <param name="NextIndex">候補の中で次に照合する文字の位置</param>
        private readonly record struct PendingEdge(
            DAGEdge<string, string> Edge, string Candidate, int NextIndex);

        private readonly TypingNode _endNode;
        private HashSet<PendingEdge> _pendingEdges = new();
        private bool _completed;

        /// <summary>最後にエッジを通過したときの到達かな。同じキーで複数到達した場合は最も先の位置</summary>
        public string ReachedKanaPrefix { get; private set; } = string.Empty;

        /// <summary>開始ノードから出るエッジを最初の候補にする</summary>
        /// <param name="startNode">お題の先頭を表すノード</param>
        /// <param name="endNode">お題の末尾を表すノード</param>
        public TypingSearch(TypingNode startNode, TypingNode endNode)
        {
            _endNode = endNode;
            AddCandidates(_pendingEdges, startNode);
        }

        /// <summary>入力を1打受け取り、進める候補を絞る</summary>
        /// <param name="key">今回押されたキー</param>
        /// <returns>入力ミス、受理、または入力完了</returns>
        public SearchResult Input(char key)
        {
            if (_completed)
                return SearchResult.Completed;

            // 今の候補を走査しながら、次のキーで使う候補を別に集める
            var nextEdges = new HashSet<PendingEdge>();
            string reachedKanaPrefix = string.Empty;
            foreach (var pending in _pendingEdges)
            {
                if (pending.Candidate[pending.NextIndex] != key)
                    continue;

                int nextIndex = pending.NextIndex + 1;
                if (nextIndex < pending.Candidate.Length)
                {
                    // ローマ字候補の途中なので、次に照合する位置だけ進める
                    nextEdges.Add(pending with { NextIndex = nextIndex });
                    continue;
                }

                var destination = pending.Edge.Node;
                string kanaPrefix = destination.Data;
                if (destination == _endNode)
                {
                    ReachedKanaPrefix = kanaPrefix;
                    _completed = true;
                    return SearchResult.Completed;
                }

                if (kanaPrefix.Length > reachedKanaPrefix.Length)
                    reachedKanaPrefix = kanaPrefix;

                // 次のエッジは次のキーから照合する
                AddCandidates(nextEdges, destination);
            }

            // ミスしたキーでは候補と照合位置を更新しない
            if (nextEdges.Count == 0)
                return SearchResult.Miss;

            if (reachedKanaPrefix.Length > 0)
                ReachedKanaPrefix = reachedKanaPrefix;

            _pendingEdges = nextEdges;
            return SearchResult.Accepted;
        }

        /// <summary>指定ノードから出るエッジのローマ字候補を先頭から登録する</summary>
        /// <param name="pendingEdges">候補を追加する集合</param>
        /// <param name="node">次に進むエッジの出発ノード</param>
        private static void AddCandidates(HashSet<PendingEdge> pendingEdges, DAGNode<string, string> node)
        {
            foreach (var edge in node.Edges)
            {
                foreach (var condition in edge.Conditions)
                    pendingEdges.Add(new PendingEdge(edge, condition.ConditionObj, 0));
            }
        }
    }
}
