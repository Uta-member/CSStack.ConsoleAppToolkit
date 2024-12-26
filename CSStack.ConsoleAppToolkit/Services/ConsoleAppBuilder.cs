using Microsoft.Extensions.DependencyInjection;

namespace CSStack.ConsoleAppToolkit
{
    /// <summary>
    /// コンソールアプリに必要なクラスをDIコンテナに登録するクラス
    /// </summary>
    public static class ConsoleAppBuilder
    {
        /// <summary>
        /// コンソールアプリに必要なクラスをDIコンテナに登録する
        /// </summary>
        /// <param name="services"></param>
        public static void AddConsoleApp(this IServiceCollection services)
        {
            services.AddTransient<ProgramControllerFactory>();
            services.AddTransient<ConsoleAppService>();
        }
    }
}
