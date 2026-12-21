using System;
using System.Collections.Generic;
using DAG.Core;

namespace DAG.TypingOnly
{
    /// <summary>お題の文字境界と、そこまでに確定したかなを表すノード</summary>
    internal sealed class TypingNode : DAGNode<string, string>
    {
        /// <summary>このノードまでに確定したかな</summary>
        public string KanaPrefix => Data;

        public TypingNode(string kanaPrefix)
            : base(kanaPrefix ?? throw new ArgumentNullException(nameof(kanaPrefix)))
        {
        }
    }

    /// <summary>ローマ字候補を通過条件に持つエッジ</summary>
    internal sealed class TypingEdge : DAGEdge<string, string>
    {
        public TypingEdge(TypingNode destination, IEnumerable<Condition<string>> conditions)
            : base(destination, conditions)
        {
        }
    }
}
