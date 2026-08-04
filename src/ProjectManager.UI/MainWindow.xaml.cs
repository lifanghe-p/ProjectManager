using ProjectManager.ViewModels;

namespace ProjectManager.UI;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        var dialogService = new DialogService();
        var vm = new MainViewModel(dialogService);
        DataContext = vm;
        vm.LoadProjects();
    }
}
