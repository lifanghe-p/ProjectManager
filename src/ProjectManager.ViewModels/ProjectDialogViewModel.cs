using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectManager.ViewModels;

/// <summary>项目编辑对话框 ViewModel（新增/编辑共用）</summary>
public partial class ProjectDialogViewModel : ViewModelBase
{
    public Project Project { get; }
    public List<ProjectStatus> StatusOptions { get; } = Enum.GetValues<ProjectStatus>().ToList();

    public event EventHandler<bool>? RequestClose;

    public ProjectDialogViewModel(Project project) => Project = project;

    [RelayCommand]
    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Project.Name)) return;
        RequestClose?.Invoke(this, true);
    }

    [RelayCommand]
    private void Cancel() => RequestClose?.Invoke(this, false);
}
