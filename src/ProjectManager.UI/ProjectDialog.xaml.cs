using ProjectManager.Models;
using ProjectManager.ViewModels;

namespace ProjectManager.UI;

public partial class ProjectDialog : System.Windows.Window
{
    public ProjectDialog(Project project)
    {
        InitializeComponent();
        var vm = new ProjectDialogViewModel(project);
        vm.RequestClose += (s, ok) => { DialogResult = ok; Close(); };
        DataContext = vm;
    }
}
