using System;
using DAG.Definition;
using DAG.Typing;

public static class Program
{
    private static int Main(string[] args)
    {
        string answer = args.Length == 0 ? "まっちゃ" : args[0];
        TypingDAG game;
        try
        {
            game = new TypingDAG(answer, JapaneseRomajiDictionary.Create());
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
            var result = game.Input(key);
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
