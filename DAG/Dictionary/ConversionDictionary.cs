using System.Collections.Generic;

namespace DAG.Dictionary
{
    public class ConversionDictionary<TDestination, TSource> : IConversionDictionary<TDestination, TSource>
    {
        /// <summary>変換言語から入力言語への変換情報を保持する辞書</summary>
        readonly Dictionary<TDestination, TSource[]> _conversions;

        public ConversionDictionary(params ConversionDestinationToSource<TDestination, TSource>[] conversions)
        {
            // 対応表の作成
            _conversions = new();
            foreach (var conversion in conversions)
            {
                var destination = conversion.Destination;
                var sources = conversion.Source;
                // すでに変換言語が登録されている場合はスキップ
                if (_conversions.ContainsKey(destination)) continue;

                _conversions.Add(destination, sources.Clone() as TSource[]);
            }
        }

        public bool TryGetCandidate(TDestination destination, out TSource[] source)
        {
            return _conversions.TryGetValue(destination, out source);
        }
    }
}
