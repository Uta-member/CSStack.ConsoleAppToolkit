namespace CSStack.ConsoleAppToolkit
{
    /// <summary>
    /// プログラムのインターフェース
    /// </summary>
    public interface IProgramController
    {
        /// <summary>
        /// プログラム引数
        /// </summary>
        ProgramArgDefine[] ProgramArgs { get; }

        /// <summary>
        /// コマンド引数のコード
        /// </summary>
        string[] ProgramCodes { get; }

        /// <summary>
        /// プログラム名
        /// </summary>
        string ProgramName { get; }

        /// <summary>
        /// 実行する
        /// </summary>
        void Execute(Dictionary<string, string> args);

        /// <summary>
        /// プログラム引数の型
        /// </summary>
        public sealed record ProgramArgDefine
        {
            /// <summary>
            /// プログラム引数のコード
            /// </summary>
            public required string[] Codes { get; init; }

            /// <summary>
            /// プログラム引数の説明
            /// </summary>
            public required string Description { get; init; }
        }
    }
}
