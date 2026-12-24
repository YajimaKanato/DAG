using System;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>同じ先頭部分を持つローマ字候補の経路を共有する</summary>
    public sealed class SharedPrefixGraphBuilder : ITypingGraphBuilder
    {
        public (TypingNode StartNode, TypingNode EndNode) Build(
            string answer, IConversionDictionary<string, string> dictionary)
        {
            throw new NotImplementedException();
        }
    }
}
