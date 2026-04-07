using Microsoft.AspNetCore.Mvc;
using MiniTask.Application.DTOs;
using MiniTask.Application.Interfaces;
using MiniTask.Core.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MiniTask.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] TaskItemStatus? status = null, [FromQuery] DateTime? dueDate = null)
    {
        var tasks = await _taskService.GetTasksAsync(page, pageSize, status, dueDate);
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItemDto>> GetTask(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound();

        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemDto>> CreateTask(CreateTaskItemDto createDto)
    {
        var createdTask = await _taskService.CreateTaskAsync(createDto);
        return CreatedAtAction(nameof(GetTask), new { id = createdTask.Id }, createdTask);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTask(int id, UpdateTaskItemDto updateDto)
    {
        var success = await _taskService.UpdateTaskAsync(id, updateDto);
        if (!success)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var success = await _taskService.DeleteTaskAsync(id);
        if (!success)
            return NotFound();

        return NoContent();
    }
}
