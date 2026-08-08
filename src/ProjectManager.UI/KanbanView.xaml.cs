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

    private void Card_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        // 松手即复位，避免上一次拖拽被取消后残留 true 导致误触
        _isDragging = false;
    }

    private void Card_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (_isDragging) return; // 防止重复进入拖拽
        if (e.LeftButton != MouseButtonState.Pressed) return;
        if (sender is not FrameworkElement card) return;
        if (card.DataContext is not TaskItem) return;

        var pos = e.GetPosition(null);
        if (Math.Abs(pos.X - _dragStartPoint.X) < 5 && Math.Abs(pos.Y - _dragStartPoint.Y) < 5)
            return;

        _isDragging = true;
        var task = (TaskItem)card.DataContext;
        var data = new DataObject("application/pm.task", task.Id);
        try
        {
            DragDrop.DoDragDrop(card, data, DragDropEffects.Move);
        }
        finally
        {
            // 无论拖拽是被接收还是取消，结束后都复位
            _isDragging = false;
        }
    }

    private void Card_GiveFeedback(object sender, GiveFeedbackEventArgs e)
    {
        // 拖拽过程中给出光标反馈（可放置=手型，不可放置=禁止）
        e.UseDefaultCursors = false;
        Mouse.SetCursor((e.Effects & DragDropEffects.Move) != 0 ? Cursors.Hand : Cursors.No);
        e.Handled = true;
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
    }
}
