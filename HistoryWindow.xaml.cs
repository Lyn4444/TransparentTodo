using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using TransparentTodo.Data;
using TransparentTodo.Models;

namespace TransparentTodo
{
    public partial class HistoryWindow : Window
    {
        public ObservableCollection<HistoryTodoItemViewModel> HistoryItems { get; set; }
        private readonly DatabaseService _databaseService;

        public HistoryWindow(DatabaseService databaseService)
        {
            try
            {
                InitializeComponent();
                _databaseService = databaseService;
                HistoryItems = new ObservableCollection<HistoryTodoItemViewModel>();
                HistoryItemsControl.ItemsSource = HistoryItems;
                
                LoadHistoryTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"历史窗口初始化失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadHistoryTodos()
        {
            try
            {
                HistoryItems.Clear();
                var historyTodos = _databaseService.GetAllHistoryTodos();
                
                foreach (var todo in historyTodos)
                {
                    HistoryItems.Add(new HistoryTodoItemViewModel(todo, _databaseService));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载历史数据失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
            UpdateStatusText();
        }

        private void LoadHistoryTodosByDate(DateTime date)
        {
            try
            {
                HistoryItems.Clear();
                var historyTodos = _databaseService.GetTodosByStartDate(date);
                
                foreach (var todo in historyTodos)
                {
                    HistoryItems.Add(new HistoryTodoItemViewModel(todo, _databaseService));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"按日期加载历史数据失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
            UpdateStatusText();
        }

        private void UpdateStatusText()
        {
            StatusTextBlock.Text = $"共 {HistoryItems.Count} 条记录";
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

        private void FilterDatePicker_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (FilterDatePicker.SelectedDate.HasValue)
            {
                LoadHistoryTodosByDate(FilterDatePicker.SelectedDate.Value);
            }
        }

        private void ClearFilterButton_Click(object sender, RoutedEventArgs e)
        {
            FilterDatePicker.SelectedDate = null;
            LoadHistoryTodos();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (FilterDatePicker.SelectedDate.HasValue)
            {
                LoadHistoryTodosByDate(FilterDatePicker.SelectedDate.Value);
            }
            else
            {
                LoadHistoryTodos();
            }
        }

        private void DeleteHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.Tag is HistoryTodoItemViewModel viewModel)
            {
                var result = MessageBox.Show($"确定要删除这条TODO记录吗？\n\n{viewModel.Text}", 
                                           "确认删除", 
                                           MessageBoxButton.YesNo, 
                                           MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    _databaseService.DeleteTodoItem(viewModel.Id);
                    
                    // 重新加载数据
                    if (FilterDatePicker.SelectedDate.HasValue)
                    {
                        LoadHistoryTodosByDate(FilterDatePicker.SelectedDate.Value);
                    }
                    else
                    {
                        LoadHistoryTodos();
                    }

                    // 删除后通知主窗口刷新
                    TryRefreshMainTodos();
                }
            }
        }

        private void BulkDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItems = HistoryItems.Where(x => x.IsSelected).ToList();
                if (selectedItems.Count == 0)
                {
                    MessageBox.Show("请先勾选要删除的记录。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var confirm = MessageBox.Show($"确定要删除选中的 {selectedItems.Count} 条记录吗？", "确认批量删除", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (confirm != MessageBoxResult.Yes)
                {
                    return;
                }

                foreach (var vm in selectedItems)
                {
                    _databaseService.DeleteTodoItem(vm.Id);
                }

                // 删除后刷新列表（按当前筛选状态）
                if (FilterDatePicker.SelectedDate.HasValue)
                {
                    LoadHistoryTodosByDate(FilterDatePicker.SelectedDate.Value);
                }
                else
                {
                    LoadHistoryTodos();
                }

                // 通知主窗口刷新
                TryRefreshMainTodos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量删除失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 新增：尝试通知主窗口刷新今日/主列表
        private void TryRefreshMainTodos()
        {
            if (this.Owner is MainWindow main)
            {
                main.RefreshTodoList();
            }
        }
    }

    public class HistoryTodoItemViewModel : INotifyPropertyChanged
    {
        private readonly TodoItem _todoItem;
        private readonly DatabaseService _databaseService;
        private bool _isSelected;

        public HistoryTodoItemViewModel(TodoItem todoItem, DatabaseService databaseService)
        {
            _todoItem = todoItem;
            _databaseService = databaseService;
        }

        public int Id => _todoItem.Id;

        public string Text => _todoItem.Content;

        public bool IsCompleted => _todoItem.IsCompleted;

        public DateTime CreatedDate => _todoItem.CreatedDate;

        public string CreatedDateString => _todoItem.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss");

        public DateTime? StartDate => _todoItem.StartDate;

        public int? DurationDays => _todoItem.DurationDays;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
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