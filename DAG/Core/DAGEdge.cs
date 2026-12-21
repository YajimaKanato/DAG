using System;
using System.Collections.Generic;

namespace DAG.Core
{
    /// <summary>到着ノードと、通過に必要な条件列を持つエッジ</summary>
    /// <typeparam name="TCondition">条件の型</typeparam>
    /// <typeparam name="TNodeData">ノードにひもづくデータの型</typeparam>
    public abstract class DAGEdge<TCondition, TNodeData>
    {
        /// <summary>到達ノード</summary>
        readonly DAGNode<TCondition, TNodeData> _node;
        /// <summary>通過に必要な条件列</summary>
        readonly List<Condition<TCondition>> _conditions;

        /// <summary>到達ノードを取得するプロパティ</summary>
        public DAGNode<TCondition, TNodeData> Node => _node;
        /// <summary>条件列を取得するプロパティ</summary>
        public IReadOnlyList<Condition<TCondition>> Conditions => _conditions;

        public DAGEdge(DAGNode<TCondition, TNodeData> node, IEnumerable<Condition<TCondition>> conditions)
        {
            _node = node
                ?? throw new ArgumentException(nameof(node));
            ArgumentNullException.ThrowIfNull(conditions);
            _conditions = new(conditions);
        }
    }
}
