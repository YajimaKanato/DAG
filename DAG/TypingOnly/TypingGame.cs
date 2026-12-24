using System;
using DAG.Definition;
using DAG.Dictionary;

namespace DAG.TypingOnly
{
    /// <summary>変換辞書からタイピング用のDAGを作り、キーを1打ずつ判定する</summary>
    public sealed class TypingGame
    {
        private readonly TypingSearch _search;

        /// <summary>複数文字エッジでタイピングゲームを初期化する</summary>
        public TypingGame(string answer, IConversionDictionary<string, string> dictionary)
            : this(answer, dictionary, new MultiCharacterGraphBuilder())
        {
        }

        /// <summary>指定されたビルダーでグラフを作り、探索を初期化する</summary>
        /// <param name="answer">お題のかな文字列</param>
        /// <param name="dictionary">かなの区間からローマ字候補を取得する辞書</param>
        /// <param name="graphBuilder">グラフの構築方法</param>
        public TypingGame(
            string answer,
            IConversionDictionary<string, string> dictionary,
            ITypingGraphBuilder graphBuilder)
        {
            ArgumentException.ThrowIfNullOrEmpty(answer);
            ArgumentNullException.ThrowIfNull(dictionary);
            ArgumentNullException.ThrowIfNull(graphBuilder);

            var (startNode, endNode) = graphBuilder.Build(answer, dictionary);
            _search = new TypingSearch(startNode, endNode);
        }

        /// <summary>最後にエッジを通過したときの到達かな</summary>
        public string ReachedKanaPrefix => _search.ReachedKanaPrefix;

        /// <summary>押されたキーを探索に渡し、入力結果を返す</summary>
        /// <param name="key">今回押されたキー</param>
        /// <returns>入力ミス、受理、または入力完了</returns>
        public SearchResult Input(char key) => _search.Input(key);
    }
}
