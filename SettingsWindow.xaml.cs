using System;
using System.Windows;
using System.Windows.Input;

namespace TransparentTodo
{
    public partial class SettingsWindow : Window
    {
        private MainWindow _mainWindow;
        
        public SettingsWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
            
            // 从本地设置初始化控件
            var settings = SettingsManager.Load() ?? new AppSettings();
            OpacitySlider.Value = settings.Opacity > 0 ? settings.Opacity : _mainWindow.Opacity;
            OpacityValueText.Text = $"{(int)(OpacitySlider.Value * 100)}%";
            TopMostCheckBox.IsChecked = _mainWindow.Topmost;
            StartupCheckBox.IsChecked = SettingsManager.IsStartupEnabled() || settings.Startup;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (OpacityValueText != null)
            {
                OpacityValueText.Text = $"{(int)(e.NewValue * 100)}%";
            }
            
            // 实时应用到主窗口并保存
            if (_mainWindow != null)
            {
                _mainWindow.Opacity = e.NewValue;
            }
            var settings = SettingsManager.Load() ?? new AppSettings();
            settings.Opacity = e.NewValue;
            SettingsManager.Save(settings);
        }

        private void TopMostCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            // 实时更新主窗口的置顶状态，并保存
            if (_mainWindow != null)
            {
                _mainWindow.Topmost = TopMostCheckBox.IsChecked == true;
            }
            var settings = SettingsManager.Load() ?? new AppSettings();
            // 目前 AppSettings 未包含 Topmost，我们只应用到界面，不持久化。
        }

        private void StartupCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            bool enable = StartupCheckBox.IsChecked == true;
            SettingsManager.SetStartupEnabled(enable);
            var settings = SettingsManager.Load() ?? new AppSettings();
            settings.Startup = enable;
            SettingsManager.Save(settings);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // 应用设置到主窗口并保存
            if (_mainWindow != null)
            {
                _mainWindow.Opacity = OpacitySlider.Value;
                _mainWindow.Topmost = TopMostCheckBox.IsChecked == true;
            }

            var settings = SettingsManager.Load() ?? new AppSettings();
            settings.Opacity = OpacitySlider.Value;
            settings.Startup = StartupCheckBox.IsChecked == true;
            SettingsManager.Save(settings);
            SettingsManager.SetStartupEnabled(settings.Startup);
            
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            // 取消时不保存设置
            this.Close();
        }
    }
}