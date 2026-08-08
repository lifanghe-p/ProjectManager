using ProjectManager.Models;
using System.Collections.Generic;

namespace ProjectManager.Services.Contracts;

public interface IBoardColumnService
{
    List<BoardColumn> GetByProject(Guid projectId);
    BoardColumn? GetById(Guid id);
    BoardColumn Add(BoardColumn column);
    void Update(BoardColumn column);
    void Delete(Guid id);
}
