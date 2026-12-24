# DAGでローマ字タイピングを判定する

同じ「まっちゃ」でも、`mattya` と `mattixya` では答えの区切り方が変わります。このリポジトリでは、有向非巡回グラフ（DAG）で複数の区切り方を表し、キーが1つ届くたびに進める経路を絞ります。

## ブラウザで試す

お題と変換辞書を共通にして、グラフの構築方法を3種類用意しました。

| 構築方法 | エッジの作り方 |
| --- | --- |
| [複数文字エッジ版](https://yajimakanato.github.io/DAG/) | かなの区間を打てるローマ字候補を1本のエッジに載せる |
| [単文字エッジ版](https://yajimakanato.github.io/DAG/?mode=single) | ローマ字候補ごとに、1キーずつ進む経路を作る |
| [共通プレフィックス版](https://yajimakanato.github.io/DAG/?mode=shared) | 同じノードから始まる候補の共通の先頭部分を、1本の経路にまとめる |

どのデモでも、お題の読みを変えたり、キー入力で進める経路を確認したりできます。「まっちゃ」の `ttya` と `tti` が、各版でどう枝分かれするか見比べられます。

## コンソールで試す

.NET 10 SDKを使います。リポジトリのルートで、実行したい方のコマンドを選びます。

```sh
dotnet run -- --typing-only                # タイピング専用版
dotnet run -- --typing-only めっっちゃ      # お題の読みを指定
dotnet run                                 # 汎用DAG探索を使う版
dotnet run -- めっっちゃ
```

お題を省略すると「まっちゃ」が出題されます。キーを間違えても候補と入力位置は維持されるので、そのまま正しいキーを打ち直せます。途中で終了するには Esc を押します。

| お題 | 入力例 |
| --- | --- |
| まっちゃ | `mattya`、`mattixya` |
| めっっちゃ | `meltuttya` |
| あんぱん | `annpann`、`anpann` |

## タイピング専用版からコードを読む

技術記事のサンプルは [`DAG/TypingOnly`](DAG/TypingOnly) にあります。入力は `char`、エッジの条件はローマ字候補の `string`、進捗は次に照合する文字の位置を表す `int` です。

| ファイル | 役割 |
| --- | --- |
| [`TypingNode.cs`](DAG/TypingOnly/TypingNode.cs) | かなの区切り位置と、そこから出るエッジを持ちます |
| [`TypingEdge.cs`](DAG/TypingOnly/TypingEdge.cs) | 到着ノードとローマ字候補を持ちます |
| [`TypingGame.cs`](DAG/TypingOnly/TypingGame.cs) | ビルダーで作ったDAGを使って入力を判定します |
| [`GraphBuilder/`](DAG/TypingOnly/GraphBuilder) | お題と変換辞書からDAGを作るビルダーをまとめています |
| [`PendingEdge.cs`](DAG/TypingOnly/PendingEdge.cs) | 照合するエッジ、ローマ字候補、次に比べる文字の位置を持ちます |
| [`TypingSearch.cs`](DAG/TypingOnly/TypingSearch.cs) | 次のキーで続けられる候補を残します |

3種類のビルダーは、まず答えの先頭・末尾・各文字の境界にノードを置きます。その間のかなを辞書で引き、末尾まで進める区間を選びます。単文字エッジ版と共通プレフィックス版では、さらにローマ字候補の途中にもノードを置きます。

入力時は **エッジ・ローマ字候補・次の照合位置** を候補ごとに持ちます。部分一致なら同じエッジに残り、候補を打ち切ったら到着ノードから出るエッジへ進みます。末尾に着いた候補があれば入力完了です。

## 汎用DAG探索を使う版

[`DAG/Core`](DAG/Core) にはノード、エッジ、条件と、探索セッション [`DAGSearch<TInput, TCondition, TProgress, TNodeData>`](DAG/Core/DAGSearch.cs) があります。条件判定は派生クラスで `Match` をオーバーライドして定義します。基底クラスの探索セッションは、その結果を使って候補を更新します。ノードは用途に応じたデータを `Data` に持てます。タイピングでは、その位置までのかなを入れています。

[`TypingDAG.cs`](DAG/Typing/TypingDAG.cs) は、`Match` でキー1文字とローマ字候補を照合し、この探索をタイピングに使う例です。両方のコンソール版は [日本語の変換辞書](DAG/Typing/JapaneseRomajiDictionary.cs) を共有します。たとえば途中の「ん」を `n` で打つ「あんぱん」では、辞書側で「んぱ」に `npa` を対応させています。
