using ProjectManager.Models;
using System.Collections.Generic;

namespace ProjectManager.Services.Contracts;

public interface IProjectService
{
    List<Project> GetAll();
    Project? GetById(Guid id);
    Project Add(Project project);
    void Update(Project project);
    void Delete(Guid id);
}
