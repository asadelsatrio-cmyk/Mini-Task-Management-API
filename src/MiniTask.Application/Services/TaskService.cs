using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiniTask.Application.DTOs;
using MiniTask.Application.Interfaces;
using MiniTask.Core.Entities;
using MiniTask.Core.Interfaces;

namespace MiniTask.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskItemDto>> GetTasksAsync(int pageNumber, int pageSize, Core.Enums.TaskItemStatus? status = null, DateTime? dueDate = null)
    {
        var tasks = await _taskRepository.GetAllAsync(pageNumber, pageSize, status, dueDate);
        return tasks.Select(t => new TaskItemDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            DueDate = t.DueDate,
            CreatedAt = t.CreatedAt
        });
    }

    public async Task<TaskItemDto?> GetTaskByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) return null;

        return new TaskItemDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt
        };
    }

    public async Task<TaskItemDto> CreateTaskAsync(CreateTaskItemDto createDto)
    {
        var taskItem = new TaskItem
        {
            Title = createDto.Title,
            Description = createDto.Description,
            DueDate = createDto.DueDate,
            Status = Core.Enums.TaskItemStatus.Todo,
            CreatedAt = DateTime.UtcNow
        };

        var createdTask = await _taskRepository.AddAsync(taskItem);

        return new TaskItemDto
        {
            Id = createdTask.Id,
            Title = createdTask.Title,
            Description = createdTask.Description,
            Status = createdTask.Status,
            DueDate = createdTask.DueDate,
            CreatedAt = createdTask.CreatedAt
        };
    }

    public async Task<bool> UpdateTaskAsync(int id, UpdateTaskItemDto updateDto)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) return false;

        task.Title = updateDto.Title;
        task.Description = updateDto.Description;
        task.Status = updateDto.Status;
        task.DueDate = updateDto.DueDate;

        await _taskRepository.UpdateAsync(task);
        return true;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) return false;

        await _taskRepository.DeleteAsync(task);
        return true;
    }
}
