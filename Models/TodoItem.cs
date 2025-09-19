using System;

namespace TransparentTodo.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? StartDate { get; set; }
        public int? DurationDays { get; set; }
        public bool IsDeleted { get; set; }
        
        // 计算结束日期的属性
        public DateTime? EndDate
        {
            get
            {
                if (StartDate.HasValue && DurationDays.HasValue)
                {
                    return StartDate.Value.AddDays(DurationDays.Value);
                }
                return null;
            }
        }
        
        public TodoItem()
        {
            CreatedDate = DateTime.Now;
            StartDate = DateTime.Today; // 默认开始时间是当天
            IsCompleted = false;
            IsDeleted = false;
        }
        
        public TodoItem(string content) : this()
        {
            Content = content;
        }
        
        public TodoItem(string content, DateTime? startDate, int? durationDays) : this()
        {
            Content = content;
            StartDate = startDate ?? DateTime.Today; // 如果没有指定开始日期，默认为当天
            DurationDays = durationDays;
        }
    }
}