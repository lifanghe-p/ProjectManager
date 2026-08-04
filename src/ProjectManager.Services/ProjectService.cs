using Microsoft.EntityFrameworkCore;
using ProjectManager.Data;
using ProjectManager.Models;
using ProjectManager.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManager.Services;

/// <summary>项目服务：提供项目的增删改查，并自动初始化默认看板列</summary>
public class ProjectService : IProjectService
{
    public List<Project> GetAll()
    {
        using var db = DbContextFactory.Create();
        return db.Projects.OrderBy(p => p.CreatedAt).ToList();
    }

    public Project? GetById(Guid id)
    {
        using var db = DbContextFactory.Create();
        return db.Projects
            .Include(p => p.BoardColumns)
            .Include(p => p.Tasks)
            .FirstOrDefault(p => p.Id == id);
    }

    public Project Add(Project project)
    {
        if (project.BoardColumns.Count == 0)
            project.BoardColumns = DefaultBoardColumns();

        using var db = DbContextFactory.Create();
        db.Projects.Add(project);
        db.SaveChanges();
        return project;
    }

    public void Update(Project project)
    {
        using var db = DbContextFactory.Create();
        var existing = db.Projects.FirstOrDefault(p => p.Id == project.Id);
        if (existing == null) return;
        existing.Name = project.Name;
        existing.Description = project.Description;
        existing.Color = project.Color;
        existing.StartDate = project.StartDate;
        existing.DueDate = project.DueDate;
        existing.Status = project.Status;
        existing.IsArchived = project.IsArchived;
        existing.UpdatedAt = DateTime.Now;
        db.SaveChanges();
    }

    public void Delete(Guid id)
    {
        using var db = DbContextFactory.Create();
        var p = db.Projects
            .Include(x => x.BoardColumns)
            .Include(x => x.Tasks)
            .FirstOrDefault(x => x.Id == id);
        if (p != null)
        {
            db.Projects.Remove(p);
            db.SaveChanges();
        }
    }

    /// <summary>新建项目时自动生成的默认看板列（用户后续可在 P2 自定义增删）</summary>
    private static List<BoardColumn> DefaultBoardColumns()
    {
        return new List<BoardColumn>
        {
            new() { Name = "待办", Color = "#9E9E9E", SortOrder = 0, MappedState = TaskState.Todo },
            new() { Name = "进行中", Color = "#2196F3", SortOrder = 1, MappedState = TaskState.InProgress },
            new() { Name = "已完成", Color = "#4CAF50", SortOrder = 2, MappedState = TaskState.Done, IsDoneColumn = true },
            new() { Name = "挂起", Color = "#FF9800", SortOrder = 3, MappedState = TaskState.OnHold },
        };
    }
}
