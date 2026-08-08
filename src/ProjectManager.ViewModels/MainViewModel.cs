using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectManager.Models;
using ProjectManager.Services;
using ProjectManager.Services.Contracts;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace ProjectManager.ViewModels;

/// <summary>主窗口 ViewModel：管理项目列表、选中项目的任务列表、看板与 CRUD 命令</summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IProjectService _projectService = new ProjectService();
    private readonly ITaskService _taskService = new TaskService();
    private readonly IBoardColumnService _boardColumnService = new BoardColumnService();
    private readonly IDialogService _dialogService;

    [ObservableProperty] private ObservableCollection<Project> _projects = new();
    [ObservableProperty] private Project? _selectedProject;
    [ObservableProperty] private ObservableCollection<TaskItem> _tasks = new();
    [ObservableProperty] private TaskItem? _selectedTask;
    [ObservableProperty] private string _statusText = "就绪";

    // —— 看板状态 ——
    [ObservableProperty] private ObservableCollection<KanbanColumnGroup> _boardGroups = new();
    [ObservableProperty] private string _searchText = string.Empty;

    public MainViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
    }

    public void LoadProjects()
    {
        var list = _projectService.GetAll();
        Projects = new ObservableCollection<Project>(list);
        StatusText = $"共 {list.Count} 个项目";
    }

    partial void OnSelectedProjectChanged(Project? oldValue, Project? newValue)
    {
        LoadTasks();
        RefreshBoard();
    }

    partial void OnSearchTextChanged(string value)
    {
        RefreshBoard();
    }

    private void LoadTasks()
    {
        Tasks = new ObservableCollection<TaskItem>();
        SelectedTask = null;
        if (SelectedProject == null) return;
        var list = _taskService.GetByProject(SelectedProject.Id);
        Tasks = new ObservableCollection<TaskItem>(list);
    }

    /// <summary>根据当前项目与搜索关键词，重建看板分组</summary>
    public void RefreshBoard()
    {
        BoardGroups = new ObservableCollection<KanbanColumnGroup>();
        if (SelectedProject == null) return;

        var cols = _boardColumnService.GetByProject(SelectedProject.Id)
            .OrderBy(c => c.SortOrder).ToList();
        var tasks = _taskService.GetByProject(SelectedProject.Id);

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var s = SearchText.Trim();
            tasks = tasks.Where(t =>
                (t.Code ?? "").Contains(s, StringComparison.OrdinalIgnoreCase) ||
                (t.Title ?? "").Contains(s, StringComparison.OrdinalIgnoreCase) ||
                (t.Assignee ?? "").Contains(s, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        foreach (var col in cols)
        {
            var group = new KanbanColumnGroup(col);
            foreach (var t in tasks.Where(t => t.BoardColumnId == col.Id))
                group.Tasks.Add(t);
            BoardGroups.Add(group);
        }
    }

    /// <summary>拖拽落点时调用：将任务移动到目标列，并同步其状态</summary>
    public void MoveTask(Guid taskId, Guid columnId)
    {
        if (SelectedProject == null) return;
        var task = _taskService.GetById(taskId);
        if (task == null) return;
        if (task.BoardColumnId == columnId) return;

        var col = _boardColumnService.GetById(columnId);
        task.BoardColumnId = columnId;
        task.State = col?.MappedState ?? task.State;
        task.UpdatedAt = DateTime.Now;
        _taskService.Update(task);

        StatusText = $"任务 {task.Code} 已移动到「{col?.Name}」";
        RefreshBoard();
        LoadTasks();
        SelectedTask = Tasks.FirstOrDefault(t => t.Id == taskId);
    }

    [RelayCommand]
    private void Refresh() => LoadProjects();

    [RelayCommand]
    private void NewProject()
    {
        var project = new Project { StartDate = DateTime.Today };
        if (_dialogService.ShowProjectDialog(project) == true)
        {
            _projectService.Add(project);
            var prev = project.Id;
            LoadProjects();
            SelectedProject = Projects.FirstOrDefault(p => p.Id == prev);
        }
    }

    [RelayCommand]
    private void EditProject()
    {
        if (SelectedProject == null) return;
        var id = SelectedProject.Id;
        if (_dialogService.ShowProjectDialog(SelectedProject) == true)
            _projectService.Update(SelectedProject);
        LoadProjects();
        SelectedProject = Projects.FirstOrDefault(p => p.Id == id);
    }

    [RelayCommand]
    private void DeleteProject()
    {
        if (SelectedProject == null) return;
        var id = SelectedProject.Id;
        _projectService.Delete(id);
        if (SelectedProject != null && SelectedProject.Id == id) SelectedProject = null;
        LoadProjects();
    }

    [RelayCommand]
    private void NewTask()
    {
        if (SelectedProject == null) { StatusText = "请先选择一个项目"; return; }
        var boardColumns = _boardColumnService.GetByProject(SelectedProject.Id);
        var candidates = _taskService.GetSubTaskCandidates(SelectedProject.Id);
        var firstColumn = boardColumns.FirstOrDefault();
        var task = new TaskItem
        {
            ProjectId = SelectedProject.Id,
            Code = _taskService.GenerateCode(SelectedProject.Id),
            State = firstColumn?.MappedState ?? TaskState.Todo,
            BoardColumnId = firstColumn?.Id,
            Priority = TaskPriority.Medium,
            Progress = 0
        };
        if (_dialogService.ShowTaskDialog(task, boardColumns, candidates) == true)
        {
            _taskService.Add(task);
            LoadTasks();
            RefreshBoard();
        }
    }

    [RelayCommand]
    private void EditTask()
    {
        if (SelectedTask == null || SelectedProject == null) return;
        var boardColumns = _boardColumnService.GetByProject(SelectedProject.Id);
        var candidates = _taskService.GetSubTaskCandidates(SelectedProject.Id, SelectedTask.Id);
        if (_dialogService.ShowTaskDialog(SelectedTask, boardColumns, candidates) == true)
        {
            _taskService.Update(SelectedTask);
            LoadTasks();
            RefreshBoard();
        }
    }

    [RelayCommand]
    private void DeleteTask()
    {
        if (SelectedTask == null) return;
        _taskService.Delete(SelectedTask.Id);
        LoadTasks();
        RefreshBoard();
    }

    // ===== 看板列管理 =====

    [RelayCommand]
    private void AddColumn()
    {
        if (SelectedProject == null) { StatusText = "请先选择一个项目"; return; }
        var name = _dialogService.ShowInputDialog("新建看板列", "列名称：", "新列");
        if (string.IsNullOrWhiteSpace(name)) return;

        var cols = _boardColumnService.GetByProject(SelectedProject.Id);
        var col = new BoardColumn
        {
            ProjectId = SelectedProject.Id,
            Name = name.Trim(),
            Color = "#6750A4",
            SortOrder = cols.Count,
            MappedState = TaskState.Todo
        };
        _boardColumnService.Add(col);
        StatusText = $"已添加看板列「{col.Name}」";
        RefreshBoard();
    }

    [RelayCommand]
    private void RenameColumn(KanbanColumnGroup? group)
    {
        if (group == null) return;
        var name = _dialogService.ShowInputDialog("重命名看板列", "列名称：", group.Column.Name);
        if (string.IsNullOrWhiteSpace(name)) return;
        group.Column.Name = name.Trim();
        _boardColumnService.Update(group.Column);
        RefreshBoard();
    }

    [RelayCommand]
    private void DeleteColumn(KanbanColumnGroup? group)
    {
        if (group == null || SelectedProject == null) return;
        if (BoardGroups.Count <= 1) { StatusText = "至少保留一个看板列"; return; }

        var idx = BoardGroups.IndexOf(group);
        var target = idx > 0 ? BoardGroups[idx - 1] : BoardGroups[1];
        var moved = group.Tasks.Count;
        foreach (var t in group.Tasks.ToList())
        {
            t.BoardColumnId = target.Column.Id;
            t.State = target.Column.MappedState;
            t.UpdatedAt = DateTime.Now;
            _taskService.Update(t);
        }
        _boardColumnService.Delete(group.Column.Id);
        StatusText = $"已删除列「{group.Column.Name}」，{moved} 个任务移至「{target.Column.Name}」";
        RefreshBoard();
        LoadTasks();
    }

    [RelayCommand]
    private void MoveColumnLeft(KanbanColumnGroup? group) => ReorderColumn(group, -1);

    [RelayCommand]
    private void MoveColumnRight(KanbanColumnGroup? group) => ReorderColumn(group, +1);

    private void ReorderColumn(KanbanColumnGroup? group, int dir)
    {
        if (group == null || SelectedProject == null) return;
        var cols = _boardColumnService.GetByProject(SelectedProject.Id)
            .OrderBy(c => c.SortOrder).ToList();
        var i = cols.FindIndex(c => c.Id == group.Column.Id);
        var j = i + dir;
        if (i < 0 || j < 0 || j >= cols.Count) return;

        var tmp = cols[i].SortOrder;
        cols[i].SortOrder = cols[j].SortOrder;
        cols[j].SortOrder = tmp;
        _boardColumnService.Update(cols[i]);
        _boardColumnService.Update(cols[j]);
        RefreshBoard();
    }
}
