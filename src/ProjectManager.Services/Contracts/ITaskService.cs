using ProjectManager.Models;
using System.Collections.Generic;

namespace ProjectManager.Services.Contracts;

public interface ITaskService
{
    List<TaskItem> GetByProject(Guid projectId);
    TaskItem? GetById(Guid id);
    TaskItem Add(TaskItem task);
    void Update(TaskItem task);
    void Delete(Guid id);
    string GenerateCode(Guid projectId);
    List<TaskItem> GetSubTaskCandidates(Guid projectId, Guid? excludeId = null);
}
