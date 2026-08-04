using System;

namespace ProjectManager.Models;

/// <summary>里程碑（用于任务计划/排期）</summary>
public class Milestone
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
}
