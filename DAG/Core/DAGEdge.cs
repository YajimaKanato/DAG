using System;
using System.Collections.Generic;

namespace DAG.Core
{
    /// <summary>到着ノードと、通過に必要な条件列を持つエッジ</summary>
    /// <typeparam name="T">条件の型</typeparam>
    public sealed class DAGEdge<T>
    {
        /// <summary>到達ノード</summary>
        readonly DAGNode<T> _node;
        /// <summary>通過に必要な条件列</summary>
        readonly List<Condition<T>> _conditions;

        /// <summary>到達ノードを取得するプロパティ</summary>
        public DAGNode<T> Node => _node;
        /// <summary>条件列を取得するプロパティ</summary>
        public IReadOnlyList<Condition<T>> Conditions => _conditions;

        public DAGEdge(DAGNode<T> node, IEnumerable<Condition<T>> conditions)
        {
            _node = node
                ?? throw new ArgumentException(nameof(node));
            ArgumentNullException.ThrowIfNull(conditions);
            _conditions = new(conditions);
        }
    }
}
