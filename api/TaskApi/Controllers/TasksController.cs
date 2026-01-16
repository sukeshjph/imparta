using Microsoft.AspNetCore.Mvc;
using TaskApi.DTOs;
using TaskApi.Services;

namespace TaskApi.Controllers;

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
    public ActionResult<IEnumerable<TaskResponseDto>> GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<TaskResponseDto> GetById(Guid id)
    {
        var task = _taskService.GetById(id);
        return task == null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskResponseDto> Create([FromBody] CreateTaskRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required");
        }

        var created = _taskService.Create(request with { Title = request.Title.Trim() });
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public ActionResult<TaskResponseDto> Update(Guid id, [FromBody] UpdateTaskRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest("Title is required");
        }

        var updated = _taskService.Update(id, request with { Title = request.Title.Trim() });
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(Guid id)
    {
        return _taskService.Delete(id) ? NoContent() : NotFound();
    }

    [HttpPost("{id}/status")]
    public ActionResult<TaskResponseDto> UpdateStatus(Guid id, [FromBody] UpdateStatusRequestDto request)
    {
        var updated = _taskService.UpdateStatus(id, request);
        return updated == null ? NotFound() : Ok(updated);
    }
}
