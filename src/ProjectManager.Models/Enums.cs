namespace ProjectManager.Models;

/// <summary>项目状态</summary>
public enum ProjectStatus
{
    Planning = 0,
    Active = 1,
    Completed = 2,
    Archived = 3
}

/// <summary>任务优先级</summary>
public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Urgent = 3
}

/// <summary>
/// 默认任务状态枚举。
/// 看板列（BoardColumn）可自定义，此枚举用于列的默认状态映射。
/// </summary>
public enum TaskState
{
    Todo = 0,
    InProgress = 1,
    Done = 2,
    OnHold = 3,
    Cancelled = 4
}
