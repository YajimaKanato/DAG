namespace DAG.TypingOnly
{
    /// <summary>次のキーで照合する候補。同じエッジでも候補や照合位置が違えば個別に持つ</summary>
    /// <param name="Edge">照合中のローマ字候補が属するエッジ</param>
    /// <param name="Candidate">照合中のローマ字候補</param>
    /// <param name="NextIndex">候補の中で次に照合する文字の位置</param>
    internal readonly record struct PendingEdge(
        TypingEdge Edge, string Candidate, int NextIndex);
}
