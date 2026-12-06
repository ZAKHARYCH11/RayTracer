using Microsoft.Win32;
using RayTracer.Controllers;
using RayTracer.Views;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace RayTracer
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private MainController? _controller;

        protected override void OnStartup(StartupEventArgs e)
        {
            const string restartFlag = "--gpu-restarted";
            bool alreadyRestarted = e.Args.Contains(restartFlag);

            if (!alreadyRestarted && EnsureHighPerformanceGpu() && !Debugger.IsAttached)
            {
                Process.Start(new ProcessStartInfo(Environment.ProcessPath!)
                {
                    UseShellExecute = true,
                    Arguments = string.Join(" ", e.Args.Append(restartFlag).Select(a => $"\"{a}\""))
                });
                Shutdown();
                return;
            }

            base.OnStartup(e);

            var mainWindow = new MainWindow();
            _controller = new MainController(mainWindow);

            mainWindow.Show();
        }

        /// <summary>s
        /// Запрашивает у Windows запуск приложения с высокопроизводительным GPU
        /// </summary>
        /// <returns>true, если настройка применена</returns>
        private static bool EnsureHighPerformanceGpu()
        {
            const string keyPath = @"Software\Microsoft\DirectX\UserGpuPreferences";
            const string wanted = "GpuPreference=2;";

            string? exe = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exe)) return false;
            if (Path.GetFileNameWithoutExtension(exe).Equals("dotnet", StringComparison.OrdinalIgnoreCase))
                return false;

            try
            {
                using RegistryKey key = Registry.CurrentUser.CreateSubKey(keyPath);
                if (key.GetValue(exe) as string == wanted) return false;

                key.SetValue(exe, wanted, RegistryValueKind.String);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

}
