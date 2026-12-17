using System.Collections.Generic;

namespace DAG.Core
{
    /// <summary>DAGにおけるノード</summary>
    /// <typeparam name="T">条件の型</typeparam>
    public sealed class DAGNode<T>
    {
        /// <summary>エッジリスト</summary>
        readonly List<DAGEdge<T>> _edges = new();

        /// <summary>エッジリストを取得するプロパティ</summary>
        public IReadOnlyList<DAGEdge<T>> Edges => _edges;

        /// <summary>
        /// エッジ追加メソッド
        /// </summary>
        /// <param name="edge">追加するエッジ</param>
        public void AddEdge(DAGEdge<T> edge)
        {
            _edges.Add(edge);
        }
    }
}
