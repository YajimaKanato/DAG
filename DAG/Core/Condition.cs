namespace DAG.Core
{
    /// <summary>エッジ通過条件ValueObject</summary>
    /// <typeparam name="T">通過条件の型パラメータ</typeparam>
    /// <param name="ConditionObj">通過条件データ</param>
    public readonly record struct Condition<T>(T ConditionObj)
    {
        
    }
}
