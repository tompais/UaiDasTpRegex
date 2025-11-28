using Microsoft.Extensions.DependencyInjection;
using UaiDasTpRegex.Infrastructure;
using UaiDasTpRegex.Presentation;

namespace UaiDasTpRegex
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            
            var serviceProvider = DependencyInjection.ConfigureServices();
            var mainForm = serviceProvider.GetRequiredService<MainForm>();
            
            Application.Run(mainForm);
        }
    }
}