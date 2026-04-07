using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MiniTask.Application.DTOs;
using MiniTask.Core.Enums;

namespace MiniTask.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskItemDto>> GetTasksAsync(int pageNumber, int pageSize, TaskItemStatus? status = null, DateTime? dueDate = null);
    Task<TaskItemDto?> GetTaskByIdAsync(int id);
    Task<TaskItemDto> CreateTaskAsync(CreateTaskItemDto createDto);
    Task<bool> UpdateTaskAsync(int id, UpdateTaskItemDto updateDto);
    Task<bool> DeleteTaskAsync(int id);
}
