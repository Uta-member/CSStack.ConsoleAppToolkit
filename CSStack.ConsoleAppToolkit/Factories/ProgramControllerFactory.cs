namespace CSStack.ConsoleAppToolkit
{
    /// <summary>
    /// プログラムコントローラのファクトリ
    /// </summary>
    public sealed class ProgramControllerFactory
    {
        private readonly IEnumerable<IProgramController> _controllers;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="controllers">プログラムコントローラのリスト</param>
        public ProgramControllerFactory(IEnumerable<IProgramController> controllers)
        {
            _controllers = controllers;
        }

        /// <summary>
        /// コードからプログラムコントローラを生成する
        /// </summary>
        /// <param name="programCode"></param>
        /// <returns></returns>
        /// <exception cref="ControllerNotFoundException"></exception>
        public IProgramController CreateController(string programCode)
        {
            var targetProgram = _controllers.FirstOrDefault(
                x => x.ProgramCodes.Any(y => y.ToLower() == programCode.ToLower()));
            if (targetProgram == null)
            {
                throw new ControllerNotFoundException();
            }
            return targetProgram;
        }

        /// <summary>
        /// 全てのプログラムコントローラを取得する
        /// </summary>
        /// <returns></returns>
        public IEnumerable<IProgramController> GetAllControllers()
        {
            return _controllers;
        }
    }
}
