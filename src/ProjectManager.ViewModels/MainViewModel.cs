using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectManager.Models;
using ProjectManager.Services;
using ProjectManager.Services.Contracts;
using System.Collections.ObjectModel;
using System.Linq;

namespace ProjectManager.ViewModels;

/// <summary>主窗口 ViewModel：管理项目列表、选中项目的任务列表，以及 CRUD 命令</summary>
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
    }

    private void LoadTasks()
    {
        Tasks = new ObservableCollection<TaskItem>();
        SelectedTask = null;
        if (SelectedProject == null) return;
        var list = _taskService.GetByProject(SelectedProject.Id);
        Tasks = new ObservableCollection<TaskItem>(list);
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
        }
    }

    [RelayCommand]
    private void EditTask()
    {
        if (SelectedTask == null || SelectedProject == null) return;
        var boardColumns = _boardColumnService.GetByProject(SelectedProject.Id);
        var candidates = _taskService.GetSubTaskCandidates(SelectedProject.Id, SelectedTask.Id);
        if (_dialogService.ShowTaskDialog(SelectedTask, boardColumns, candidates) == true)
            _taskService.Update(SelectedTask);
        LoadTasks();
    }

    [RelayCommand]
    private void DeleteTask()
    {
        if (SelectedTask == null) return;
        _taskService.Delete(SelectedTask.Id);
        LoadTasks();
    }
}
