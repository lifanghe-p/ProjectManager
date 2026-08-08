using ProjectManager.Models;
using System.Collections.Generic;

namespace ProjectManager.ViewModels;

/// <summary>对话框服务契约（由 UI 层实现，解耦 ViewModel 与具体窗口）</summary>
public interface IDialogService
{
    bool? ShowProjectDialog(Project project);
    bool? ShowTaskDialog(TaskItem task, List<BoardColumn> boardColumns, List<TaskItem> parentCandidates);

    /// <summary>通用单行输入对话框。返回用户输入的文本；取消则返回 null。</summary>
    string? ShowInputDialog(string title, string prompt, string defaultValue = "");
}
