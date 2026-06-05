# Compare Version String

C# でバージョン文字列を比較する小さなサンプルです。

`1`、`2.1`、`3.2.1` のようなドット区切りの数値バージョンを比較できます。比較対象にはワイルドカード `*` も指定でき、該当するパートに到達した時点で一致として扱います。

## Features

- ドット区切りの数値バージョンを比較
- 桁数の異なるバージョンを比較
- `*` を使ったワイルドカード比較
- `List<string>.Sort` で使える比較関数の例を含む

## Comparison Rules

`CompareVersionString(x, y)` は次の値を返します。

| Return value | Meaning |
| --- | --- |
| `-1` | `x` is lower than `y` |
| `0` | `x` equals `y` |
| `1` | `x` is greater than `y` |

比較は左から順に、各パートを整数として行います。

```text
1       < 2
2.1     > 2.0
3.2.1   > 3.2
3.2.1   < 3.2.2
```

どちらかのパートが `*` の場合は、その時点で一致として扱います。

```text
1       = *
2.1     = 2.*
3.2.1   = 3.*
3.2.1   = 3.2.*
```

## Usage

`CompareVersionString.cs` には、比較関数と実行例が含まれています。

```csharp
var result = CompareVersionString("3.2.1", "3.2.0");

if (result > 0) {
    Console.WriteLine("3.2.1 is greater than 3.2.0");
}
```

ソート時の比較関数としても使えます。

```csharp
var versions = new List<string> {
    "0", "1", "2", "3",
    "2.0", "2.1", "2.2",
    "3.1", "3.2", "3.2.1"
};

versions.Sort((x, y) => CompareVersionString(x, y));
```

## Requirements

ファイルを直接指定して実行するには .NET 10 以降が必要です。

## Run

このファイルは C# のトップレベルステートメントを使ったサンプルです。

.NET 10 以降では、ファイルを直接指定して実行できます。

```sh
dotnet run CompareVersionString.cs
```

.NET 9 以前で試す場合は、通常の .NET コンソールプロジェクトを作成し、`CompareVersionString.cs` の内容を `Program.cs` に配置して実行してください。

```sh
dotnet run
```

`dotnet-script` を使う場合:

```sh
dotnet script CompareVersionString.cs
```

## Example Output

```text
# Compare a and x
1 and 0: >
1 and 1: =
1 and 2: <
1 and *: =
# Compare a.b and x.y
2.1 and 1: >
2.1 and 2: >
2.1 and 3: <
2.1 and 1.*: >
2.1 and 2.0: >
2.1 and 2.1: =
2.1 and 2.2: <
2.1 and 2.*: =
2.1 and 3.*: <
# Compare a.b.c and x.y.z
3.2.1 and 2: >
3.2.1 and 3: >
3.2.1 and 4: <
3.2.1 and 2.*: >
3.2.1 and 3.1: >
3.2.1 and 3.2: >
3.2.1 and 3.3: <
3.2.1 and 3.*: =
3.2.1 and 4.*: <
3.2.1 and 3.2.0: >
3.2.1 and 3.2.1: =
3.2.1 and 3.2.2: <
3.2.1 and 3.2.*: =
```

## Notes

- バージョン文字列の先頭から、数値、`.`、`*` で構成される部分を取り出して比較します。
- 先頭が対応していない形式の場合は `ArgumentException` を投げます。
- 数値パートは `int.Parse` で処理されます。

## License

This project is licensed under the Zero-Clause BSD license.

商用利用、改変、再配布、非公開利用、プロプライエタリ製品への組み込みが可能です。ソースコードの公開義務や著作権表示の保持義務はありません。
