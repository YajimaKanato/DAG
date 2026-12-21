using System;
using System.Collections.Generic;
using DAG.Definition;

namespace DAG.Core
{
    /// <summary>DAG探索セッションクラス</summary>
    /// <typeparam name="TInput">入力の型パラメータ</typeparam>
    /// <typeparam name="TCondition">条件の型パラメータ</typeparam>
    /// <typeparam name="TProgress">進捗度を表す型パラメータ</typeparam>
    /// <typeparam name="TNodeData">ノードにひもづくデータの型</typeparam>
    public abstract class DAGSearch<TInput, TCondition, TProgress, TNodeData>
    {
        /// <summary>途中まで進んでいるエッジを定義したオブジェクト</summary>
        /// <param name="Edge">途中まで進んでいるエッジ</param>
        /// <param name="Condition">条件</param>
        /// <param name="Progress">条件のどれくらいの進捗度と比較するか</param>
        readonly record struct PendingEdge(DAGEdge<TCondition, TNodeData> Edge, TCondition Condition, TProgress Progress);

        /// <summary>初期進捗度</summary>
        readonly TProgress _initialProgress;
        /// <summary>最後のノード</summary>
        readonly DAGNode<TCondition, TNodeData> _endNode;
        /// <summary>探索エッジ群</summary>
        HashSet<PendingEdge> _pendingEdges = new();

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="startNode">開始ノード</param>
        /// <param name="endNode">終了ノード</param>
        /// <param name="initialProgress">初期進捗度</param>
        /// <exception cref="ArgumentNullException">引数がnull</exception>
        protected DAGSearch(DAGNode<TCondition, TNodeData> startNode,
            DAGNode<TCondition, TNodeData> endNode,
            TProgress initialProgress)
        {
            _endNode = endNode
                ?? throw new ArgumentNullException(nameof(endNode));
            _initialProgress = initialProgress;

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
                var result = Match(pendingEdge.Condition, pendingEdge.Progress, input, out var nextProgress);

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
                        nextEdges.Add(pendingEdge with { Progress = nextProgress });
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
        void AddPendingEdge(HashSet<PendingEdge> edges, DAGNode<TCondition, TNodeData> node)
        {
            if (node == null) return;

            foreach (var edge in node.Edges)
            {
                if (edge == null) continue;
                foreach (var condition in edge.Conditions)
                {
                    // 条件を取得
                    var value = condition.ConditionObj;
                    // 探索エッジの初期設定
                    edges.Add(new PendingEdge(edge, value, _initialProgress));
                }
            }
        }

        /// <summary>
        /// 条件判定メソッド
        /// </summary>
        /// <param name="condition">条件</param>
        /// <param name="progress">現在の進捗度。判定中は変更しない</param>
        /// <param name="input">入力</param>
        /// <param name="nextProgress">次回の照合に使う進捗度</param>
        /// <returns>判定結果</returns>
        protected abstract ConditionResult Match(TCondition condition, TProgress progress, TInput input, out TProgress nextProgress);
    }
}

