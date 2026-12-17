using System;

namespace DAG.Dictionary
{
    /// <summary>変換候補を取得する機能を持つインターフェース</summary>
    /// <typeparam name="TDestination">変換後言語</typeparam>
    /// <typeparam name="TSource">変換元言語</typeparam>
    public interface IConversionDictionary<TDestination, TSource>
    {
        /// <summary>変換言語から入力言語の候補を取得するメソッド</summary>
        /// <param name="destination">変換言語</param>
        /// <param name="source">入力言語の候補</param>
        /// <returns>取得に成功したかどうか</returns>
        bool TryGetCandidate(TDestination destination, out TSource[] source);
    }   
}
