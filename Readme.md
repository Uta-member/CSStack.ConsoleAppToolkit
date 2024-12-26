# コンソールアプリケーションツールキット
このツールキットはコンソールアプリを手軽に素早く作成するためのものです。  
コマンドラインからの入力の受け付けやループ処理などのようなものを自動で処理してくれます。  

# 使い方
このツールキットでは「hogehoge.exe 処理 /引数1=値 /引数2=値 --オプション」という形でコマンドを受け付けるので、一度に複数の処理を行うことはできない構造になっています。  
処理1つ1つのことを「プログラムコントローラ」と呼ぶこととします。

## 1. プログラムコントローラの作り方
プログラムコントローラは必ず`IProgramController`を実装します。
以下、例です。

```csharp:PrinterInstallController.cs
using CSStack.ConsoleAppToolkit;
using static CSStack.ConsoleAppToolkit.IProgramController;

public sealed class PrinterInstallController : IProgramController
{
    public ProgramArgDefine[] ProgramArgs =>
    [
        new ProgramArgDefine() { Codes = ["name"], Description = "インストールするプリンタ名を指定できます。i /name=\"プリンタ名\"" }];

    public string[] ProgramCodes => ["i", "install"];

    public string ProgramName => "プリンタインストール";

    public void Execute(Dictionary<string, string> args)
    {
        Console.WriteLine("プリンタインストールを行います");
    }
}
```
Executeメソッドが実際に呼び出される部分です。引数にはコマンドライン引数の「/」始まりで「=」が挟まっている文字列のキーと値が渡ってきます。  
「=」が無かったり「/」で始まっていないものは無視されます。また、値はダブルクォーテーションで囲っても囲わなくてもTrimされるので囲われていない状態で渡ってきます。
```
hogehoge.exe install /name="HogeHogePrinter" /aaa hogehoge --puni
↓
args
キー: name, 値: HogeHogePrinter
```
ProgramCodeはコマンドライン引数の最初に指定されるプログラムコードで、複数設定できます。  
なお、ProgramCodeの比較は小文字に変換されて行われるので、大文字と小文字の区別はしません。  
ProgramNameは画面上のヘルプなどに表示される名前です。  
ProgramArgsは画面上のヘルプ等に表示される引数リストです。できるだけ仕様に沿った説明を書くようにしてください。  

## 2. アプリ内での使い方
内部でConsole.WriteLineを使用しているので、基本的にコンソールアプリケーションでしか使えません。
DIコンテナを使ったやり方もできるような設計になっています。

```csharp: Program.cs
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Reflection;
using CSStack.ConsoleAppToolkit;

public sealed class Program
{
    private static void Main(string[] args)
    {
        FileVersionInfo ver = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location);

        // インスタンス化する場合
        IEnumerable<IProgramController> programControllers = [
            new PrinterInstallController(),
            // 他にあれば全てインスタンス化する
            ];
        ProgramControllerFactory programControllerFactory = new ProgramControllerFactory(programControllers);
        ConsoleAppService consoleAppService = new ConsoleAppService(programControllerFactory);
        consoleAppService.Start("プリンタ管理アプリ CLI版", args, $"プリンタ管理アプリ CLI版\r\nバージョン: {ver.FileVersion}\r\n");

        // DIコンテナを使用する場合
        var services = new ServiceCollection();

        // DIコンテナにIProgramControllerを実装したクラスを全て登録する
        services.AddTransient<IProgramController, PrinterInstallController>();

        services.AddConsoleApp();

        var serviceProvider = services.BuildServiceProvider();

        consoleAppService = serviceProvider.GetRequiredService<ConsoleAppService>();
        consoleAppService.Start("プリンタ管理アプリ CLI版", args, $"プリンタ管理アプリ CLI版\r\nバージョン: {ver.FileVersion}\r\n");
    }
}
```
おすすめはDIコンテナを使用する方法です。インスタンス化する方法だとファクトリを作ったりするのも大変ですし、プログラムコントローラを全てインスタンス化する必要があるため、DIコンテナを使用したほうがパフォーマンス的にも良いです。