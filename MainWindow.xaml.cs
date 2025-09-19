using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TransparentTodo.Data;
using TransparentTodo.Models;
using System.Windows.Media;

namespace TransparentTodo
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<TodoItemViewModel> TodoItems { get; set; }
        private readonly DatabaseService _databaseService;

        public MainWindow()
        {
            try
            {
                InitializeComponent();

                // 设置任务栏图标（使用应用资源中的矢量图标）
                var icon = Application.Current.Resources["AppIconImage"] as ImageSource;
                if (icon != null)
                {
                    this.Icon = icon;
                }

                // 启动时应用保存的设置（透明度/自启动）
                var settings = SettingsManager.Load() ?? new AppSettings();
                this.Opacity = settings.Opacity;
                SettingsManager.SetStartupEnabled(settings.Startup);
                SettingsManager.Save(settings); // 若首次运行则写入默认设置

                 // 首次打开应用时，开始日期默认显示为今天
                 StartDatePicker.SelectedDate = DateTime.Today;
                 _databaseService = new DatabaseService();
                 TodoItems = new ObservableCollection<TodoItemViewModel>();
                 TodoItemsControl.ItemsSource = TodoItems;
                 
                 LoadTodos();
             }
             catch (Exception ex)
             {
                 MessageBox.Show($"应用程序初始化失败：{ex.Message}\n\n详细信息：{ex.StackTrace}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                 Application.Current.Shutdown();
             }
        }

        // 新增：供子窗口调用以刷新主列表
        public void RefreshTodoList()
        {
            LoadTodos();
        }

        private void LoadTodos()
        {
            TodoItems.Clear();
            
            // 先加载今日TODO
            var todayTodos = _databaseService.GetTodayTodos();
            foreach (var todo in todayTodos)
            {
                TodoItems.Add(new TodoItemViewModel(todo, _databaseService));
            }
            
            // 再加载历史TODO（排除今日的）
            var historyTodos = _databaseService.GetAllHistoryTodos()
                .Where(t => t.CreatedDate.Date != DateTime.Today)
                .Take(5); // 只显示最近5个历史TODO
            
            foreach (var todo in historyTodos)
            {
                TodoItems.Add(new TodoItemViewModel(todo, _databaseService));
            }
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

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewTask();
        }

        private void NewTaskTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddNewTask();
            }
        }

        private void AddNewTask()
        {
            string taskText = NewTaskTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(taskText))
            {
                DateTime? startDate = StartDatePicker.SelectedDate;
                
                // 解析时限天数
                int? durationDays = null;
                if (!string.IsNullOrWhiteSpace(DurationTextBox.Text))
                {
                    if (int.TryParse(DurationTextBox.Text, out int days) && days > 0)
                    {
                        durationDays = days;
                    }
                    else
                    {
                        ToastNotification.Show("时限必须是正整数！", this);
                        DurationTextBox.Focus();
                        return;
                    }
                }
                
                // 如果没有选择开始日期，默认为今天
                if (!startDate.HasValue)
                {
                    startDate = DateTime.Today;
                }
                
                var newTodo = new TodoItem(taskText, startDate, durationDays);
                _databaseService.AddTodoItem(newTodo);
                LoadTodos(); // 重新加载TODO列表
                
                // 清空输入框并将开始日期重置为今天，便于下一次快速添加今日任务
                NewTaskTextBox.Text = string.Empty;
                StartDatePicker.SelectedDate = DateTime.Today; // 添加后自动调整回当天
                DurationTextBox.Text = string.Empty;
                NewTaskTextBox.Focus();
            }
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is TodoItemViewModel viewModel)
            {
                _databaseService.DeleteTodoItem(viewModel.Id);
                LoadTodos(); // 重新加载TODO列表
            }
        }

        private void TodoCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            // 复选框状态已通过数据绑定自动更新
        }

        private void TodoCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            // 复选框状态已通过数据绑定自动更新
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow(this);
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();
        }

        private void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HistoryWindow historyWindow = new HistoryWindow(_databaseService);
                historyWindow.Owner = this;
                historyWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                // 全局兜底：即使构造或XAML解析阶段异常也能提示
                MessageBox.Show($"打开历史窗口失败：{ex.Message}\n\n{ex.StackTrace}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.WindowState = WindowState.Minimized;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"最小化窗口失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class TodoItemViewModel : INotifyPropertyChanged
    {
        private readonly TodoItem _todoItem;
        private readonly DatabaseService _databaseService;

        public TodoItemViewModel(TodoItem todoItem, DatabaseService databaseService)
        {
            _todoItem = todoItem;
            _databaseService = databaseService;
        }

        public int Id => _todoItem.Id;

        public string Text
        {
            get => _todoItem.Content;
            set
            {
                _todoItem.Content = value;
                _databaseService.UpdateTodoItem(_todoItem);
                OnPropertyChanged(nameof(Text));
            }
        }

        public bool IsCompleted
        {
            get => _todoItem.IsCompleted;
            set
            {
                _todoItem.IsCompleted = value;
                if (value)
                {
                    _todoItem.CompletedDate = DateTime.Now;
                }
                else
                {
                    _todoItem.CompletedDate = null;
                }
                _databaseService.UpdateTodoItem(_todoItem);
                OnPropertyChanged(nameof(IsCompleted));
            }
        }

        public DateTime CreatedDate => _todoItem.CreatedDate;

        public DateTime? StartDate
        {
            get => _todoItem.StartDate;
            set
            {
                _todoItem.StartDate = value;
                _databaseService.UpdateTodoItem(_todoItem);
                OnPropertyChanged(nameof(StartDate));
                OnPropertyChanged(nameof(StartDateDisplay));
                OnPropertyChanged(nameof(EndDateDisplay));
                OnPropertyChanged(nameof(RemainingDaysText));
                OnPropertyChanged(nameof(IsOverdue));
                OnPropertyChanged(nameof(IsDueToday));
            }
        }
        
        public int? DurationDays
        {
            get => _todoItem.DurationDays;
            set
            {
                _todoItem.DurationDays = value;
                _databaseService.UpdateTodoItem(_todoItem);
                OnPropertyChanged(nameof(DurationDays));
                OnPropertyChanged(nameof(EndDateDisplay));
                OnPropertyChanged(nameof(RemainingDaysText));
                OnPropertyChanged(nameof(IsOverdue));
                OnPropertyChanged(nameof(IsDueToday));
            }
        }
        
        public string StartDateDisplay
        {
            get
            {
                if (StartDate.HasValue)
                {
                    return $"开始: {StartDate.Value:yyyy-MM-dd}";
                }
                return "";
            }
        }
        
        public string EndDateDisplay
        {
            get
            {
                if (_todoItem.EndDate.HasValue)
                {
                    return $"结束: {_todoItem.EndDate.Value:yyyy-MM-dd}";
                }
                return "";
            }
        }
        
        public string RemainingDaysText
        {
            get
            {
                if (!StartDate.HasValue || !DurationDays.HasValue) return "";
                
                var today = DateTime.Today;
                var endDate = StartDate.Value.Date.AddDays(DurationDays.Value);
                var remainingDays = (endDate - today).Days;
                
                if (remainingDays < 0)
                {
                    return $"已过期 {Math.Abs(remainingDays)} 天";
                }
                else if (remainingDays == 0)
                {
                    return "今天到期";
                }
                else
                {
                    return $"剩余 {remainingDays} 天";
                }
            }
        }
        
        public bool IsOverdue
        {
            get
            {
                if (!StartDate.HasValue || !DurationDays.HasValue) return false;
                var endDate = StartDate.Value.Date.AddDays(DurationDays.Value);
                return DateTime.Today > endDate;
            }
        }
        
        public bool IsDueToday
        {
            get
            {
                if (!StartDate.HasValue || !DurationDays.HasValue) return false;
                var endDate = StartDate.Value.Date.AddDays(DurationDays.Value);
                return DateTime.Today == endDate;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}