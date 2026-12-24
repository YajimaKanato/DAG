using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>お題と変換辞書から、タイピング判定用のDAGを作る</summary>
    public interface ITypingGraphBuilder
    {
        /// <summary>グラフを構築し、お題の先頭と末尾のノードを返す</summary>
        /// <param name="answer">お題のかな文字列</param>
        /// <param name="dictionary">かなの区間からローマ字候補を取得する辞書</param>
        (TypingNode StartNode, TypingNode EndNode) Build(
            string answer, IConversionDictionary<string, string> dictionary);
    }
}
