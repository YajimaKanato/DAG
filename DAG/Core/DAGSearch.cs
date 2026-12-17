using System;
using System.Collections.Generic;
using DAG.Definition;

namespace DAG.Core
{
    /// <summary>DAG探索セッションクラス</summary>
    /// <typeparam name="TInput">入力の型パラメータ</typeparam>
    /// <typeparam name="TCondition">条件の型パラメータ</typeparam>
    /// <typeparam name="TProgress">進捗度を表す型パラメータ</typeparam>
    public sealed class DAGSearch<TInput, TCondition, TProgress>
    {
        /// <summary>途中まで進んでいるエッジを定義したオブジェクト</summary>
        /// <param name="Edge">途中まで進んでいるエッジ</param>
        /// <param name="Condition">条件</param>
        /// <param name="Progress">条件のどれくらいの進捗度と比較するか</param>
        readonly record struct PendingEdge(DAGEdge<TCondition> Edge, TCondition Condition, TProgress Progress);

        /// <summary>初期進捗度</summary>
        readonly TProgress _initialProgress;
        /// <summary>最後のノード</summary>
        readonly DAGNode<TCondition> _endNode;
        /// <summary>条件判定メソッド</summary>
        readonly Func<TCondition, TProgress, TInput, (ConditionResult, TProgress)> _match;
        /// <summary>探索エッジ群</summary>
        HashSet<PendingEdge> _pendingEdges = new();

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="startNode">開始ノード</param>
        /// <param name="endNode">終了ノード</param>
        /// <param name="initialProgress">初期進捗度</param>
        /// <param name="match">TProgressを変更しないような条件判定メソッド</param>
        /// <exception cref="ArgumentNullException">引数がnull</exception>
        public DAGSearch(DAGNode<TCondition> startNode,
            DAGNode<TCondition> endNode,
            TProgress initialProgress,
            Func<TCondition, TProgress, TInput, (ConditionResult, TProgress)> match)
        {
            _endNode = endNode
                ?? throw new ArgumentNullException(nameof(endNode));
            _initialProgress = initialProgress;
            _match = match
                ?? throw new ArgumentNullException(nameof(match));

            AddPendingEdge(_pendingEdges, startNode);
        }

        /// <summary>
        /// 入力に対してグラフを進められるか探索するメソッド
        /// </summary>
        /// <param name="input">入力</param>
        /// <returns>探索結果</returns>
        public SearchResult Search(TInput input)
        {
            // 次に探索するエッジ群
            var nextEdges = new HashSet<PendingEdge>();

            // 探索エッジについて走査
            foreach (var pendingEdge in _pendingEdges)
            {
                // 条件判定を行う
                var (result, progress) = _match(pendingEdge.Condition, pendingEdge.Progress, input);

                switch (result)
                {
                    case ConditionResult.Match:
                        // 到達ノードを取得
                        var reachedNode = pendingEdge.Edge?.Node;

                        // ゴールに到達したら終了
                        if (reachedNode != null && ReferenceEquals(reachedNode, _endNode))
                            return SearchResult.Completed;

                        // エッジがつながっている場合そのエッジを登録
                        AddPendingEdge(nextEdges, reachedNode);
                        break;
                    case ConditionResult.PartialMatch:
                        // 進捗を更新して探索エッジとして登録
                        nextEdges.Add(pendingEdge with { Progress = progress });
                        break;
                    default:
                        break;
                }
            }

            // 次に探索するエッジがなければミス
            if (nextEdges.Count <= 0)
                return SearchResult.Miss;

            // 次に探索するエッジを保存して受理
            _pendingEdges = nextEdges;
            return SearchResult.Accepted;
        }

        /// <summary>
        /// 条件判定待ちのエッジを追加するメソッド
        /// </summary>
        /// <param name="edges">条件判定待ちエッジのコレクション</param>
        /// <param name="node">ノード</param>
        void AddPendingEdge(HashSet<PendingEdge> edges, DAGNode<TCondition> node)
        {
            if (node == null) return;

            foreach (var edge in node.Edges)
            {
                if (edge == null) continue;
                foreach (var condition in edge?.Conditions)
                {
                    // 条件を取得
                    var value = condition.ConditionObj;
                    // 探索エッジの初期設定
                    edges.Add(new PendingEdge(edge, value, _initialProgress));
                }
            }
        }
    }
}

