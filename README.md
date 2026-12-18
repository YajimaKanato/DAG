# DAGの実装とタイピングゲームへの応用

有向非巡回グラフ（DAG）を使って、日本語のお題に対する複数のローマ字入力を1打ずつ判定するサンプルです

たとえば「まっちゃ」は `mattya` でも `mattixya` でも入力できます

## Webデモ

[ブラウザでDAGタイピングを試す](https://yajimakanato.github.io/DAG/)

お題を入力するとDAGが表示され、ローマ字を1キーずつ打つと、通過済みのエッジと残っている候補を確認できます

## 実行方法

.NET 10 SDKを用意して、リポジトリのルートで実行します

```sh
dotnet run
dotnet run -- めっっちゃ
dotnet run -- あんぱん
```

引数を省略したときのお題は「まっちゃ」です

正しいキーで判定が進み、ミスしたキーは `[キー:ミス]` と表示されます

最後まで打つとミスの回数が表示されます。途中で終了するにはEscを押します

| お題 | 入力例 |
| --- | --- |
| まっちゃ | `mattya`、`mattixya` |
| めっっちゃ | `meltuttya` |
| あんぱん | `annpann`、`anpann` |

### 技術記事向けのタイピング専用版

```sh
dotnet run -- --typing-only
dotnet run -- --typing-only めっっちゃ
```

[タイピング専用版](DAG/TypingOnly)は、ノード・エッジ・探索をタイピング用の具体的な型で実装したサンプルです。入力はキー1文字、エッジの条件はローマ字候補、進捗は候補の何文字目まで打ったかを表します。変換辞書は通常版と共通です。

## DAGの実装構成

| 要素 | 役割 |
| --- | --- |
| [`DAGNode<T>`](DAG/Core/DAGNode.cs) | 自分から出ていくエッジを持つ |
| [`DAGEdge<T>`](DAG/Core/DAGEdge.cs) | 到着ノードと、エッジを通るための条件候補を持つ |
| [`Condition<T>`](DAG/Core/Condition.cs) | 一つの条件を表す |
| [`DAGSearch<TInput, TCondition, TProgress>`](DAG/Core/DAGSearch.cs) | 入力を一つ受け取り、候補ごとに条件を判定して次の探索状態を作る |

探索セッションに開始ノード、終了ノード、初期進捗、判定関数を渡します

探索中は、**エッジ・条件・進捗**の組を候補として持ちます。条件をどう照合するかは判定関数が決めます

1. 部分一致した候補は、進捗を更新して残す
2. 完全一致した候補は、到着ノードから出るエッジへ進む
3. どの候補も進めなければ、直前の状態を維持して `Miss` を返す
4. 終了ノードに着いた候補があれば `Completed`、途中まで進めた場合は `Accepted` を返す

判定関数は前回の進捗を受け取り、更新後の値を返します。進捗に可変オブジェクトを使う場合も、受け取った状態はそのままにします

## タイピングへの応用

[`TypingDAG`](DAG/Typing/TypingDAG.cs) は、お題の先頭・末尾・各文字の境界をノードにします

二つの境界の間にあるかなを変換辞書で引き、ローマ字候補があれば前から後ろにエッジを張ります。末尾から逆順に組み立てることで、最後までたどり着けるエッジだけを追加します

「まっちゃ」なら、`[ま] [っちゃ]` の区切りで `ma + ttya`、`[ま] [っち] [ゃ]` の区切りで `ma + tti + xya` と打てます

`matt` までは両方の経路が残り、次のキーが `y` なら「っちゃ」、`i` なら「っち」を通る経路に絞られます

タイピングでは、**入力はキー1文字 `char`、条件はローマ字列 `string`、進捗は次に照合する文字の位置 `int`** としています

[`JapaneseRomajiDictionary`](DAG/Typing/JapaneseRomajiDictionary.cs) は日本語の対応表を提供します。「んぱ → `npa`」のような候補も辞書側で組み立てるため、探索セッションは他のローマ字候補と同じように1文字ずつ照合できます

```csharp
using DAG.Typing;

var game = new TypingDAG("まっちゃ", JapaneseRomajiDictionary.Create());

foreach (char key in "mattixya")
{
    var result = game.Input(key);
    System.Console.WriteLine(result); // 最後の a で Completed
}
```
