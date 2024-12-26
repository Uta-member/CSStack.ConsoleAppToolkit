namespace CSStack.ConsoleAppToolkit
{
    /// <summary>
    /// プログラムコントローラが見つからなかった場合の例外クラス
    /// </summary>
    public class ControllerNotFoundException : Exception
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="message">メッセージ</param>
        /// <param name="innerException">内部例外</param>
        public ControllerNotFoundException(string? message = null, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
