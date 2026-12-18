using System;
using DAG.Definition;
using DAG.Typing;
using DAG.TypingOnly;

public static class Program
{
    private static int Main(string[] args)
    {
        bool typingOnly = args.Length > 0 && args[0] == "--typing-only";
        int answerIndex = typingOnly ? 1 : 0;
        string answer = args.Length > answerIndex ? args[answerIndex] : "まっちゃ";
        Func<char, SearchResult> judgeKey;
        try
        {
            var dictionary = JapaneseRomajiDictionary.Create();
            judgeKey = typingOnly
                ? new TypingGame(answer, dictionary).Input
                : new TypingDAG(answer, dictionary).Input;
        }
        catch (ArgumentException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }

        bool redirected = Console.IsInputRedirected;
        Console.WriteLine($"お題 {answer}");
        if (!redirected)
            Console.WriteLine("ローマ字で入力してください（Escで終了）");

        var misses = 0;
        while (true)
        {
            char key;
            if (redirected)
            {
                int next = Console.Read();
                if (next < 0 || next == '\r' || next == '\n')
                {
                    Console.WriteLine();
                    Console.WriteLine($"未完了  ミス {misses}回");
                    return 1;
                }

                key = (char)next;
            }
            else
            {
                var keyInfo = Console.ReadKey(intercept: true);
                if (keyInfo.Key == ConsoleKey.Escape)
                    return 0;

                key = keyInfo.KeyChar;
                if (char.IsControl(key))
                    continue;
            }

            // 受け取ったキーを1打ずつ判定する
            var result = judgeKey(key);
            if (result == SearchResult.Miss)
            {
                misses++;
                Console.Write($"[{key}:ミス]");
                continue;
            }

            Console.Write(key);
            if (result == SearchResult.Completed)
            {
                Console.WriteLine();
                Console.WriteLine($"入力完了  ミス {misses}回");
                return 0;
            }
        }
    }
}
