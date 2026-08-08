using ProjectManager.Models;
using ProjectManager.ViewModels;
using System.Collections.Generic;

namespace ProjectManager.UI;

/// <summary>对话框服务实现：创建并显示具体的编辑窗口</summary>
public class DialogService : IDialogService
{
    public bool? ShowProjectDialog(Project project)
    {
        var dlg = new ProjectDialog(project) { Owner = App.Current.MainWindow };
        return dlg.ShowDialog();
    }

    public bool? ShowTaskDialog(TaskItem task, List<BoardColumn> boardColumns, List<TaskItem> parentCandidates)
    {
        var dlg = new TaskDialog(task, boardColumns, parentCandidates) { Owner = App.Current.MainWindow };
        return dlg.ShowDialog();
    }

    public string? ShowInputDialog(string title, string prompt, string defaultValue = "")
    {
        var dlg = new InputDialog(title, prompt, defaultValue) { Owner = App.Current.MainWindow };
        var result = dlg.ShowDialog();
        return result == true ? dlg.Value : null;
    }
}
