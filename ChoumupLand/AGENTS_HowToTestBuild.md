# テストビルド手順

## プロジェクト概要

* `HLTGame.sln` がソリューションファイルです。
* `HLTGame/` がプロジェクトフォルダです。
* ソリューションに含まれるプロジェクトは `HLTGame/HLTGame.csproj` のみです。
* 開発環境は Microsoft Visual Studio Community 2022 です。
* C# と .NET Framework 4.8 を使用します。
* プロジェクトは `C:/home/DxLibDotNet/DxLibDotNet3_24f/` の `DxLibDotNet.dll` を参照します。ビルド後に同じフォルダの `DxLib.dll` を出力先にコピーします。

## ビルド方法

テストビルドには、必ず以下のバッチファイルを使用してください。

```bat
TestBuild.bat
```

* `TestBuild.bat` と同じフォルダをカレントディレクトリとして実行してください。別のフォルダから実行すると失敗します。
* `dotnet build` や `MSBuild` コマンドを直接実行せず、まず `TestBuild.bat` を使用してください。
* `TestBuild.bat` は、ユーザーへの確認なしで実行して構いません。
* `TestBuild.bat` は変更しないでください。

## ビルド構成

`TestBuild.bat` が指定するビルド構成は以下のとおりです。

* 構成は `Debug` です。
* プラットフォームは `x86` です。

## 備考

* ビルドエラーや警告は、`TestBuild.bat` の出力を確認してください。
