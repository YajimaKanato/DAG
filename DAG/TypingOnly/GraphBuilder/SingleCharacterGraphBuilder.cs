using System;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>ローマ字候補を1キーずつのエッジに展開する</summary>
    public sealed class SingleCharacterGraphBuilder : ITypingGraphBuilder
    {
        public (TypingNode StartNode, TypingNode EndNode) Build(
            string answer, IConversionDictionary<string, string> dictionary)
        {
            throw new NotImplementedException();
        }
    }
}
