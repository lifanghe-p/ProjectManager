using Microsoft.EntityFrameworkCore;
using ProjectManager.Data;
using ProjectManager.Models;
using ProjectManager.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManager.Services;

/// <summary>看板列服务：自定义看板列的增删改查</summary>
public class BoardColumnService : IBoardColumnService
{
    public List<BoardColumn> GetByProject(Guid projectId)
    {
        using var db = DbContextFactory.Create();
        return db.BoardColumns
            .Where(c => c.ProjectId == projectId)
            .OrderBy(c => c.SortOrder)
            .ToList();
    }

    public BoardColumn? GetById(Guid id)
    {
        using var db = DbContextFactory.Create();
        return db.BoardColumns.FirstOrDefault(c => c.Id == id);
    }

    public BoardColumn Add(BoardColumn column)
    {
        using var db = DbContextFactory.Create();
        db.BoardColumns.Add(column);
        db.SaveChanges();
        return column;
    }

    public void Update(BoardColumn column)
    {
        using var db = DbContextFactory.Create();
        var e = db.BoardColumns.FirstOrDefault(c => c.Id == column.Id);
        if (e == null) return;
        e.Name = column.Name;
        e.Color = column.Color;
        e.SortOrder = column.SortOrder;
        e.IsDoneColumn = column.IsDoneColumn;
        e.MappedState = column.MappedState;
        db.SaveChanges();
    }

    public void Delete(Guid id)
    {
        using var db = DbContextFactory.Create();
        var e = db.BoardColumns.FirstOrDefault(c => c.Id == id);
        if (e != null)
        {
            db.BoardColumns.Remove(e);
            db.SaveChanges();
        }
    }
}
