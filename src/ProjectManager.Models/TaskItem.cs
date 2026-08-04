using System;
using System.Collections.Generic;

namespace ProjectManager.Models;

/// <summary>任务（支持子任务自关联）</summary>
public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    /// <summary>任务编号，如 PRJ-001</summary>
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // —— 自定义看板列 ——
    public Guid? BoardColumnId { get; set; }
    public BoardColumn? BoardColumn { get; set; }

    /// <summary>默认状态（与看板列映射联动）</summary>
    public TaskState State { get; set; } = TaskState.Todo;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public string? Assignee { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }

    /// <summary>完成进度 0-100</summary>
    public int Progress { get; set; }

    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }

    // —— 子任务（自关联）——
    public Guid? ParentTaskId { get; set; }
    public TaskItem? ParentTask { get; set; }
    public ICollection<TaskItem> SubTasks { get; set; } = new List<TaskItem>();

    public int SortOrder { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
