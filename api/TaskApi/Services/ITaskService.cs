using TaskApi.DTOs;

namespace TaskApi.Services;

public interface ITaskService
{
    IEnumerable<TaskResponseDto> GetAll();
    TaskResponseDto? GetById(Guid id);
    TaskResponseDto Create(CreateTaskRequestDto request);
    TaskResponseDto? Update(Guid id, UpdateTaskRequestDto request);
    bool Delete(Guid id);
    TaskResponseDto? UpdateStatus(Guid id, UpdateStatusRequestDto request);
}
