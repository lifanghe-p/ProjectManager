using System;
using System.Collections.Generic;

namespace ProjectManager.Models;

/// <summary>
/// 看板列（可自定义）。
/// 每个项目可拥有自己的看板列集合与排序，支持用户增删改。
/// </summary>
public class BoardColumn
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#9E9E9E";

    /// <summary>列显示顺序</summary>
    public int SortOrder { get; set; }

    /// <summary>是否作为“已完成”列计入项目进度</summary>
    public bool IsDoneColumn { get; set; }

    /// <summary>该列默认映射的状态</summary>
    public TaskState MappedState { get; set; } = TaskState.Todo;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
