using AutoMapper;
using TaskApi.DTOs;
using TaskApi.Models;
using TaskApi.Repositories;
using TaskStatus = TaskApi.Models.TaskStatus;

namespace TaskApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly IMapper _mapper;

    public TaskService(ITaskRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public IEnumerable<TaskResponseDto> GetAll()
    {
        var tasks = _repository.GetAll();
        return _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
    }

    public TaskResponseDto? GetById(Guid id)
    {
        var task = _repository.GetById(id);
        return task == null ? null : _mapper.Map<TaskResponseDto>(task);
    }

    public TaskResponseDto Create(CreateTaskRequestDto request)
    {
        var task = _mapper.Map<TaskItem>(request);
        task.Status = TaskStatus.Pending;

        var created = _repository.Create(task);
        return _mapper.Map<TaskResponseDto>(created);
    }

    public TaskResponseDto? Update(Guid id, UpdateTaskRequestDto request)
    {
        var existing = _repository.GetById(id);
        if (existing == null) return null;

        var task = _mapper.Map<TaskItem>(request);
        task.Id = id;
        task.CreatedAt = existing.CreatedAt;

        var updated = _repository.Update(task);
        return updated == null ? null : _mapper.Map<TaskResponseDto>(updated);
    }

    public bool Delete(Guid id)
    {
        return _repository.Delete(id);
    }

    public TaskResponseDto? UpdateStatus(Guid id, UpdateStatusRequestDto request)
    {
        var existing = _repository.GetById(id);
        if (existing == null) return null;

        existing.Status = request.Status;
        var updated = _repository.Update(existing);
        return updated == null ? null : _mapper.Map<TaskResponseDto>(updated);
    }
}
