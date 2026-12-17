namespace DAG.Dictionary
{
    /// <summary>変換言語から入力言語への変換情報を保持する構造体</summary>
    public readonly struct ConversionDestinationToSource<TDestination, TSource>
    {
        /// <summary>変換言語情報</summary>
        public readonly TDestination Destination;
        /// <summary>変換可能な入力言語群</summary>
        public readonly TSource[] Source;

        public ConversionDestinationToSource(TDestination destination, params TSource[] source)
        {
            Destination = destination;
            Source = source.Clone() as TSource[];
        }
    }
}
