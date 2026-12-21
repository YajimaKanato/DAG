using System.Collections.Generic;

namespace DAG.Core
{
    /// <summary>DAGにおけるノード</summary>
    /// <typeparam name="TCondition">条件の型</typeparam>
    /// <typeparam name="TNodeData">ノードにひもづくデータの型</typeparam>
    public abstract class DAGNode<TCondition, TNodeData>
    {
        /// <summary>エッジリスト</summary>
        readonly List<DAGEdge<TCondition, TNodeData>> _edges = new();

        /// <summary>このノードが表すデータ</summary>
        public TNodeData Data { get; }

        /// <summary>エッジリストを取得するプロパティ</summary>
        public IReadOnlyList<DAGEdge<TCondition, TNodeData>> Edges => _edges;

        /// <summary>ノードにひもづくデータを指定して作成する</summary>
        /// <param name="data">このノードが表すデータ</param>
        public DAGNode(TNodeData data)
        {
            Data = data;
        }

        /// <summary>
        /// エッジ追加メソッド
        /// </summary>
        /// <param name="edge">追加するエッジ</param>
        public void AddEdge(DAGEdge<TCondition, TNodeData> edge)
        {
            _edges.Add(edge);
        }
    }
}
