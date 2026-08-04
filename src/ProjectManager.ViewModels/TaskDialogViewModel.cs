using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManager.ViewModels;

/// <summary>任务编辑对话框 ViewModel（新增/编辑共用，支持子任务选择）</summary>
public partial class TaskDialogViewModel : ViewModelBase
{
    public TaskItem Task { get; }
    public List<BoardColumn> BoardColumns { get; }
    public List<TaskItem?> ParentOptions { get; }
    public List<TaskPriority> PriorityOptions { get; } = Enum.GetValues<TaskPriority>().ToList();
    public List<TaskState> StateOptions { get; } = Enum.GetValues<TaskState>().ToList();

    [ObservableProperty] private TaskItem? _selectedParentTask;

    public event EventHandler<bool>? RequestClose;

    public TaskDialogViewModel(TaskItem task, List<BoardColumn> boardColumns, List<TaskItem> parentCandidates)
    {
        Task = task;
        BoardColumns = boardColumns;
        ParentOptions = new List<TaskItem?>(parentCandidates) { null };
        SelectedParentTask = parentCandidates.FirstOrDefault(c => c.Id == task.ParentTaskId);
    }

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Task.Title)) return;
        Task.ParentTaskId = SelectedParentTask?.Id;
        RequestClose?.Invoke(this, true);
    }

    [RelayCommand]
    private void Cancel() => RequestClose?.Invoke(this, false);
}
