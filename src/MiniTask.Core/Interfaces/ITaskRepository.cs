using System.Collections.Generic;
using System.Threading.Tasks;
using MiniTask.Core.Entities;
using MiniTask.Core.Enums;

namespace MiniTask.Core.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(int pageNumber, int pageSize, TaskItemStatus? status = null, System.DateTime? dueDate = null);
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> AddAsync(TaskItem taskItem);
    Task UpdateAsync(TaskItem taskItem);
    Task DeleteAsync(TaskItem taskItem);
    Task<bool> ExistsAsync(int id);
}
