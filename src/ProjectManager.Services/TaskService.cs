using Microsoft.EntityFrameworkCore;
using ProjectManager.Data;
using ProjectManager.Models;
using ProjectManager.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManager.Services;

/// <summary>任务服务：任务的增删改查、编号生成、子任务候选</summary>
public class TaskService : ITaskService
{
    public List<TaskItem> GetByProject(Guid projectId)
    {
        using var db = DbContextFactory.Create();
        return db.Tasks
            .Include(t => t.BoardColumn)
            .Where(t => t.ProjectId == projectId && t.ParentTaskId == null)
            .OrderBy(t => t.SortOrder).ThenBy(t => t.CreatedAt)
            .ToList();
    }

    public TaskItem? GetById(Guid id)
    {
        using var db = DbContextFactory.Create();
        return db.Tasks.FirstOrDefault(t => t.Id == id);
    }

    public TaskItem Add(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.Code))
            task.Code = GenerateCode(task.ProjectId);
        task.CreatedAt = DateTime.Now;
        task.UpdatedAt = DateTime.Now;
        using var db = DbContextFactory.Create();
        db.Tasks.Add(task);
        db.SaveChanges();
        return task;
    }

    public void Update(TaskItem task)
    {
        using var db = DbContextFactory.Create();
        var existing = db.Tasks.FirstOrDefault(t => t.Id == task.Id);
        if (existing == null) return;
        existing.Title = task.Title;
        existing.Description = task.Description;
        existing.BoardColumnId = task.BoardColumnId;
        existing.State = task.State;
        existing.Priority = task.Priority;
        existing.Assignee = task.Assignee;
        existing.StartDate = task.StartDate;
        existing.DueDate = task.DueDate;
        existing.Progress = task.Progress;
        existing.EstimatedHours = task.EstimatedHours;
        existing.ActualHours = task.ActualHours;
        existing.ParentTaskId = task.ParentTaskId;
        existing.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void Delete(Guid id)
    {
        using var db = DbContextFactory.Create();
        var children = db.Tasks.Where(t => t.ParentTaskId == id).ToList();
        if (children.Any()) db.Tasks.RemoveRange(children);
        var t = db.Tasks.FirstOrDefault(x => x.Id == id);
        if (t != null) db.Tasks.Remove(t);
        db.SaveChanges();
    }

    public string GenerateCode(Guid projectId)
    {
        using var db = DbContextFactory.Create();
        var count = db.Tasks.Count(t => t.ProjectId == projectId);
        return "T" + (count + 1).ToString("D4");
    }

    public List<TaskItem> GetSubTaskCandidates(Guid projectId, Guid? excludeId = null)
    {
        using var db = DbContextFactory.Create();
        return db.Tasks
            .Where(t => t.ProjectId == projectId && t.ParentTaskId == null && t.Id != excludeId)
            .OrderBy(t => t.Code)
            .ToList();
    }
}
