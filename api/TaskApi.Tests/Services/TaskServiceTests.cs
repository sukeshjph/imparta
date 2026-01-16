using AutoMapper;
using FluentAssertions;
using Moq;
using TaskApi.DTOs;
using TaskApi.Mappings;
using TaskApi.Models;
using TaskApi.Repositories;
using TaskApi.Services;
using TaskStatus = TaskApi.Models.TaskStatus;

namespace TaskApi.Tests.Services;

[TestClass]
public class TaskServiceTests
{
    private Mock<ITaskRepository> _mockRepository = null!;
    private IMapper _mapper = null!;
    private TaskService _sut = null!; // System Under Test

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<ITaskRepository>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _sut = new TaskService(_mockRepository.Object, _mapper);
    }

    #region GetAll Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TasksExist_When_GetAllIsCalled_Then_ReturnsAllTasksAsDto()
    {
        // Given
        var tasks = new List<TaskItem>
        {
            new() { Id = Guid.NewGuid(), Title = "Task 1", Status = TaskStatus.Pending },
            new() { Id = Guid.NewGuid(), Title = "Task 2", Status = TaskStatus.Completed }
        };
        _mockRepository.Setup(r => r.GetAll()).Returns(tasks);

        // When
        var result = _sut.GetAll().ToList();

        // Then
        result.Should().HaveCount(2);
        result[0].Title.Should().Be("Task 1");
        result[1].Title.Should().Be("Task 2");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_NoTasksExist_When_GetAllIsCalled_Then_ReturnsEmptyCollection()
    {
        // Given
        _mockRepository.Setup(r => r.GetAll()).Returns(new List<TaskItem>());

        // When
        var result = _sut.GetAll();

        // Then
        result.Should().BeEmpty();
    }

    #endregion

    #region GetById Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_GetByIdIsCalled_Then_ReturnsTaskDto()
    {
        // Given
        var taskId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Test Task",
            Description = "Description",
            Status = TaskStatus.InProgress
        };
        _mockRepository.Setup(r => r.GetById(taskId)).Returns(task);

        // When
        var result = _sut.GetById(taskId);

        // Then
        result.Should().NotBeNull();
        result!.Id.Should().Be(taskId);
        result.Title.Should().Be("Test Task");
        result.Description.Should().Be("Description");
        result.Status.Should().Be(TaskStatus.InProgress);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_GetByIdIsCalled_Then_ReturnsNull()
    {
        // Given
        var nonExistentId = Guid.NewGuid();
        _mockRepository.Setup(r => r.GetById(nonExistentId)).Returns((TaskItem?)null);

        // When
        var result = _sut.GetById(nonExistentId);

        // Then
        result.Should().BeNull();
    }

    #endregion

    #region Create Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_ValidCreateRequest_When_CreateIsCalled_Then_TaskIsCreatedWithPendingStatus()
    {
        // Given
        var request = new CreateTaskRequestDto("New Task", "Task Description");
        var createdTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "New Task",
            Description = "Task Description",
            Status = TaskStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        _mockRepository.Setup(r => r.Create(It.IsAny<TaskItem>())).Returns(createdTask);

        // When
        var result = _sut.Create(request);

        // Then
        result.Should().NotBeNull();
        result.Title.Should().Be("New Task");
        result.Description.Should().Be("Task Description");
        result.Status.Should().Be(TaskStatus.Pending);

        _mockRepository.Verify(r => r.Create(It.Is<TaskItem>(t =>
            t.Title == "New Task" &&
            t.Status == TaskStatus.Pending)), Times.Once);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_CreateRequestWithoutDescription_When_CreateIsCalled_Then_TaskIsCreatedWithNullDescription()
    {
        // Given
        var request = new CreateTaskRequestDto("Task Without Description", null);
        var createdTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Task Without Description",
            Description = null,
            Status = TaskStatus.Pending
        };
        _mockRepository.Setup(r => r.Create(It.IsAny<TaskItem>())).Returns(createdTask);

        // When
        var result = _sut.Create(request);

        // Then
        result.Description.Should().BeNull();
    }

    #endregion

    #region Update Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_UpdateIsCalled_Then_TaskIsUpdated()
    {
        // Given
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Old Title",
            Status = TaskStatus.Pending,
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };
        var request = new UpdateTaskRequestDto("New Title", "New Description", TaskStatus.InProgress);
        var updatedTask = new TaskItem
        {
            Id = taskId,
            Title = "New Title",
            Description = "New Description",
            Status = TaskStatus.InProgress,
            CreatedAt = existingTask.CreatedAt
        };

        _mockRepository.Setup(r => r.GetById(taskId)).Returns(existingTask);
        _mockRepository.Setup(r => r.Update(It.IsAny<TaskItem>())).Returns(updatedTask);

        // When
        var result = _sut.Update(taskId, request);

        // Then
        result.Should().NotBeNull();
        result!.Title.Should().Be("New Title");
        result.Description.Should().Be("New Description");
        result.Status.Should().Be(TaskStatus.InProgress);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_UpdateIsCalled_Then_ReturnsNull()
    {
        // Given
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateTaskRequestDto("Title", "Description", TaskStatus.Completed);
        _mockRepository.Setup(r => r.GetById(nonExistentId)).Returns((TaskItem?)null);

        // When
        var result = _sut.Update(nonExistentId, request);

        // Then
        result.Should().BeNull();
        _mockRepository.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_UpdateIsCalled_Then_CreatedAtIsPreserved()
    {
        // Given
        var taskId = Guid.NewGuid();
        var originalCreatedAt = DateTime.UtcNow.AddDays(-7);
        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Original",
            CreatedAt = originalCreatedAt
        };
        var request = new UpdateTaskRequestDto("Updated", null, TaskStatus.Completed);

        _mockRepository.Setup(r => r.GetById(taskId)).Returns(existingTask);
        _mockRepository.Setup(r => r.Update(It.IsAny<TaskItem>()))
            .Returns<TaskItem>(t => t);

        // When
        _sut.Update(taskId, request);

        // Then
        _mockRepository.Verify(r => r.Update(It.Is<TaskItem>(t =>
            t.CreatedAt == originalCreatedAt)), Times.Once);
    }

    #endregion

    #region Delete Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_DeleteIsCalled_Then_ReturnsTrue()
    {
        // Given
        var taskId = Guid.NewGuid();
        _mockRepository.Setup(r => r.Delete(taskId)).Returns(true);

        // When
        var result = _sut.Delete(taskId);

        // Then
        result.Should().BeTrue();
        _mockRepository.Verify(r => r.Delete(taskId), Times.Once);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_DeleteIsCalled_Then_ReturnsFalse()
    {
        // Given
        var nonExistentId = Guid.NewGuid();
        _mockRepository.Setup(r => r.Delete(nonExistentId)).Returns(false);

        // When
        var result = _sut.Delete(nonExistentId);

        // Then
        result.Should().BeFalse();
    }

    #endregion

    #region UpdateStatus Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskIsPending_When_UpdateStatusToInProgress_Then_StatusIsUpdated()
    {
        // Given
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Task",
            Status = TaskStatus.Pending
        };
        var request = new UpdateStatusRequestDto(TaskStatus.InProgress);

        _mockRepository.Setup(r => r.GetById(taskId)).Returns(existingTask);
        _mockRepository.Setup(r => r.Update(It.IsAny<TaskItem>()))
            .Returns<TaskItem>(t => t);

        // When
        var result = _sut.UpdateStatus(taskId, request);

        // Then
        result.Should().NotBeNull();
        result!.Status.Should().Be(TaskStatus.InProgress);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskIsInProgress_When_UpdateStatusToCompleted_Then_TaskIsMarkedAsDone()
    {
        // Given
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Task",
            Status = TaskStatus.InProgress
        };
        var request = new UpdateStatusRequestDto(TaskStatus.Completed);

        _mockRepository.Setup(r => r.GetById(taskId)).Returns(existingTask);
        _mockRepository.Setup(r => r.Update(It.IsAny<TaskItem>()))
            .Returns<TaskItem>(t => t);

        // When
        var result = _sut.UpdateStatus(taskId, request);

        // Then
        result.Should().NotBeNull();
        result!.Status.Should().Be(TaskStatus.Completed);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskIsCompleted_When_UpdateStatusToPending_Then_TaskIsMarkedAsNotDone()
    {
        // Given
        var taskId = Guid.NewGuid();
        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Task",
            Status = TaskStatus.Completed
        };
        var request = new UpdateStatusRequestDto(TaskStatus.Pending);

        _mockRepository.Setup(r => r.GetById(taskId)).Returns(existingTask);
        _mockRepository.Setup(r => r.Update(It.IsAny<TaskItem>()))
            .Returns<TaskItem>(t => t);

        // When
        var result = _sut.UpdateStatus(taskId, request);

        // Then
        result.Should().NotBeNull();
        result!.Status.Should().Be(TaskStatus.Pending);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_UpdateStatusIsCalled_Then_ReturnsNull()
    {
        // Given
        var nonExistentId = Guid.NewGuid();
        var request = new UpdateStatusRequestDto(TaskStatus.Completed);
        _mockRepository.Setup(r => r.GetById(nonExistentId)).Returns((TaskItem?)null);

        // When
        var result = _sut.UpdateStatus(nonExistentId, request);

        // Then
        result.Should().BeNull();
        _mockRepository.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
    }

    #endregion
}
