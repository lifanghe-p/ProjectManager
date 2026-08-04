using ProjectManager.Models;
using ProjectManager.ViewModels;
using System.Collections.Generic;

namespace ProjectManager.UI;

public partial class TaskDialog : System.Windows.Window
{
    public TaskDialog(TaskItem task, List<BoardColumn> boardColumns, List<TaskItem> parentCandidates)
    {
        InitializeComponent();
        var vm = new TaskDialogViewModel(task, boardColumns, parentCandidates);
        vm.RequestClose += (s, ok) => { DialogResult = ok; Close(); };
        DataContext = vm;
    }
}
