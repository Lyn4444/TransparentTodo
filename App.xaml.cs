using System;
using System.IO;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.Win32;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace TransparentTodo
{
    public partial class App : Application
    {
        public App()
        {
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"未处理异常：{e.Exception.Message}\n\n{e.Exception.StackTrace}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                MessageBox.Show($"未处理异常（AppDomain）：{ex.Message}\n\n{ex.StackTrace}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            MessageBox.Show($"未观察的任务异常：{e.Exception.Message}\n\n{e.Exception.StackTrace}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            e.SetObserved();
        }
    }

    // 应用设置模型
    public class AppSettings
    {
        public double Opacity { get; set; } = 1.0;
        public bool Startup { get; set; } = true; // 默认开机自启动
    }

    // 简易设置管理器：读写本地设置 + 注册表开机自启
    public static class SettingsManager
    {
        private const string RegistryRunPath = @"SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string RegistryValueName = "TransparentTodo";

        private static string GetAppFolder()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appDataPath, "TransparentTodo");
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }
            return appFolder;
        }

        private static string GetSettingsFilePath()
        {
            return Path.Combine(GetAppFolder(), "settings.json");
        }

        public static AppSettings? Load()
        {
            try
            {
                string path = GetSettingsFilePath();
                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path);
                    return JsonSerializer.Deserialize<AppSettings>(json);
                }
            }
            catch { /* 忽略设置读取异常，采用默认值 */ }
            return null;
        }

        public static void Save(AppSettings settings)
        {
            try
            {
                string path = GetSettingsFilePath();
                var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, json);
            }
            catch { /* 忽略设置写入异常 */ }
        }

        public static bool IsStartupEnabled()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryRunPath, writable: false);
                var value = key?.GetValue(RegistryValueName) as string;
                return !string.IsNullOrEmpty(value);
            }
            catch { return false; }
        }

        public static void SetStartupEnabled(bool enable)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryRunPath, writable: true);
                if (key == null) return;

                if (enable)
                {
                    string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        key.SetValue(RegistryValueName, '"' + exePath + '"');
                    }
                }
                else
                {
                    key.DeleteValue(RegistryValueName, throwOnMissingValue: false);
                }
            }
            catch { /* 忽略注册表写入异常 */ }
        }
    }
}