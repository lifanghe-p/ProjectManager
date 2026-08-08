using ProjectManager.Models;
using ProjectManager.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ProjectManager.UI;

/// <summary>看板视图：展示多列任务卡片，支持拖拽改列</summary>
public partial class KanbanView : UserControl
{
    private Point _dragStartPoint;
    private bool _isDragging;

    public KanbanView()
    {
        InitializeComponent();
    }

    private void Card_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragStartPoint = e.GetPosition(null);
        _isDragging = false;
    }

    private void Card_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;
        if (sender is not FrameworkElement card) return;

        if (!_isDragging)
        {
            var pos = e.GetPosition(null);
            if (Math.Abs(pos.X - _dragStartPoint.X) < 5 && Math.Abs(pos.Y - _dragStartPoint.Y) < 5)
                return;
            _isDragging = true;
        }

        if (card.DataContext is not TaskItem task) return;

        var data = new DataObject("application/pm.task", task.Id);
        DragDrop.DoDragDrop(card, data, DragDropEffects.Move);
    }

    private void ColumnDragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent("application/pm.task")
            ? DragDropEffects.Move
            : DragDropEffects.None;
        e.Handled = true;
    }

    private void ColumnDrop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent("application/pm.task")) return;
        if (sender is not FrameworkElement panel) return;
        if (panel.Tag is not Guid columnId) return;

        var taskId = (Guid)e.Data.GetData("application/pm.task");
        if (DataContext is MainViewModel vm)
            vm.MoveTask(taskId, columnId);

        e.Handled = true;
        _isDragging = false;
    }
}
