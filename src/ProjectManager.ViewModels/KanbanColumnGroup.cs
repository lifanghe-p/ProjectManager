using ProjectManager.Models;
using System.Collections.ObjectModel;

namespace ProjectManager.ViewModels;

/// <summary>看板列分组：一个看板列 + 该列下的任务集合（用于看板绑定）</summary>
public class KanbanColumnGroup
{
    public BoardColumn Column { get; }

    public ObservableCollection<TaskItem> Tasks { get; } = new();

    public KanbanColumnGroup(BoardColumn column)
    {
        Column = column;
    }
}
