using System;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Media;

namespace TransparentTodo
{
    public partial class ToastNotification : Window
    {
        private DispatcherTimer _timer;
        private Window? _parentWindow;

        public ToastNotification(string message, Window? parentWindow = null)
        {
            InitializeComponent();

            // 设置任务栏图标（使用应用资源中的矢量图标）
            var icon = Application.Current.Resources["AppIconImage"] as ImageSource;
            if (icon != null)
            {
                this.Icon = icon;
            }

            _parentWindow = parentWindow;
            MessageText.Text = message;
            
            // 确保Toast显示在应用程序上层
            this.Topmost = true;
            if (_parentWindow != null)
            {
                // 设置Owner确保Toast始终在父窗口上方
                this.Owner = _parentWindow;
            }
            
            SetWindowPosition();
            
            // 设置定时器
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(2);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void SetWindowPosition()
        {
            if (_parentWindow != null)
            {
                // 获取父窗口的位置和尺寸
                double parentLeft = _parentWindow.Left;
                double parentTop = _parentWindow.Top;
                double parentWidth = _parentWindow.Width;
                
                // 计算"我的TODO清单"标题的位置
                // 标题在父窗口内部，距离顶部约35px，水平居中
                double titleCenterX = parentLeft + parentWidth / 2;
                double titleY = parentTop + 35; // 标题位置
                
                // 设置Toast位置：在标题正下方，稍微偏下一点
                this.Left = titleCenterX - this.Width / 2;
                this.Top = titleY + 25; // 在标题下方25px（标题高度约20px + 5px间距）
            }
            else
            {
                // 如果没有父窗口，显示在屏幕中央上方
                var screenWidth = SystemParameters.PrimaryScreenWidth;
                var screenHeight = SystemParameters.PrimaryScreenHeight;
                
                this.Left = (screenWidth - this.Width) / 2;
                this.Top = screenHeight / 4;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _timer.Stop();
            this.Close();
        }

        public static void Show(string message, Window? parentWindow = null)
        {
            var toast = new ToastNotification(message, parentWindow);
            toast.Show();
        }

        protected override void OnClosed(EventArgs e)
        {
            _timer?.Stop();
            base.OnClosed(e);
        }
    }
}