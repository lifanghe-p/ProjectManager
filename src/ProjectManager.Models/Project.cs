using System;
using System.Collections.Generic;

namespace ProjectManager.Models;

/// <summary>项目</summary>
public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>项目主题色（十六进制），用于看板/导航区分</summary>
    public string Color { get; set; } = "#6750A4";

    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime? DueDate { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // 导航属性
    public ICollection<BoardColumn> BoardColumns { get; set; } = new List<BoardColumn>();
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();
}
