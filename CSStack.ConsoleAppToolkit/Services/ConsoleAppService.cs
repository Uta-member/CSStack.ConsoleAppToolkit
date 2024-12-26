namespace CSStack.ConsoleAppToolkit
{
    /// <summary>
    /// プログラムの実行サービス
    /// </summary>
    public sealed class ConsoleAppService
    {
        private readonly ProgramControllerFactory _programControllerFactory;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programControllerFactory">IProgramControllerのファクトリ</param>
        public ConsoleAppService(ProgramControllerFactory programControllerFactory)
        {
            _programControllerFactory = programControllerFactory;
        }

        /// <summary>
        /// 実行する
        /// </summary>
        /// <param name="appName">アプリ名</param>
        /// <param name="commandArgs">コマンドライン引数</param>
        /// <param name="appStartMessage">アプリ開始時のメッセージ</param>
        public void Start(string appName, string[] commandArgs, string? appStartMessage = null)
        {
            if (string.IsNullOrWhiteSpace(appStartMessage))
            {
                Console.WriteLine($"{appName}\r\n");
            }
            else
            {
                Console.WriteLine(appStartMessage);
            }

            if (_programControllerFactory == null)
            {
                Console.WriteLine("アプリケーションが正しく起動されませんでした。プログラムを終了します");
                return;
            }

            List<string> programArgs = new List<string>(commandArgs.Where(x => !x.EndsWith(".exe")));

            bool isLoop = programArgs.Any(x => x.ToLower() == "--loop");

            do
            {
                IProgramController? programController = null;

                if (programArgs.Count > 0)
                {
                    var programCode = programArgs[0];
                    try
                    {
                        programController = _programControllerFactory.CreateController(programCode);
                    }
                    catch
                    {
                        Console.WriteLine("\r\n指定されたプログラムコードは存在しません\r\n");
                    }
                }

                while (programController == null)
                {
                    var allControllers = _programControllerFactory.GetAllControllers();
                    Console.WriteLine("\r\n機能一覧");
                    Console.WriteLine($"------------------------------------------------------------------------");
                    foreach (var controller in allControllers)
                    {
                        Console.WriteLine(
                            $"コード[{string.Join(", ", controller.ProgramCodes)}]: {controller.ProgramName}");
                        Console.WriteLine("\t引数");
                        foreach (var arg in controller.ProgramArgs)
                        {
                            Console.WriteLine($"\t[{string.Join(", ", arg.Codes)}]: {arg.Description}");
                        }
                        Console.WriteLine($"------------------------------------------------------------------------");
                    }
                    Console.WriteLine("コード[exit, quit]: プログラム終了");
                    Console.WriteLine($"------------------------------------------------------------------------");

                    Console.WriteLine("\r\n実行したいプログラムのコードを指定してください\r\n");

                    var programCodeArgsStr = Console.ReadLine() ?? string.Empty;
                    var programCodeArgs = programCodeArgsStr.Trim().Split(" ");
                    if (programCodeArgs.Length < 1)
                    {
                        Console.WriteLine("プログラムのコードを指定してください");
                        continue;
                    }

                    var programCode = programCodeArgs[0];

                    if (programCode.ToLower() == "exit" || programCode.ToLower() == "quit")
                    {
                        Console.WriteLine("\r\nプログラムを終了します\r\n");
                        return;
                    }

                    try
                    {
                        programController = _programControllerFactory.CreateController(programCode);
                        programArgs = [.. programCodeArgs];
                    }
                    catch (ControllerNotFoundException)
                    {
                        Console.WriteLine("指定されたプログラムは見つかりませんでした");
                    }
                    catch
                    {
                        Console.WriteLine("アプリケーションが正しく実行されていません。プログラムを終了します");
                        return;
                    }
                }

                try
                {
                    // 「/」で始まるものだけを引数として認識する
                    programArgs = programArgs.Where(x => x.StartsWith("/")).ToList();
                    Console.WriteLine($"\r\n{programController.ProgramName}を実行します");
                    Console.WriteLine($"引数: [{string.Join(", ", [.. programArgs])}]\r\n");
                    Dictionary<string, string> args = programArgs.Select(
                        x =>
                        {
                            string key = x.TrimStart('/').Split("=").First();
                            string value = x.TrimStart('/').Substring(key.Length + 1).Trim().Trim('"');
                            return new KeyValuePair<string, string>(key, value);
                        })
                        .ToDictionary();
                    programController.Execute(args);

                    Console.WriteLine("実行完了しました");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"不明なエラーが発生しました。\r\n{ex}\r\n\r\nプログラムは正常に終了しませんでした。");
                }

                programArgs = new List<string>();
            }
            while (isLoop);
        }
    }
}
