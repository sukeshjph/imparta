using FluentAssertions;
using TaskApi.Models;
using TaskApi.Repositories;
using TaskStatus = TaskApi.Models.TaskStatus;

namespace TaskApi.Tests.Repositories;

[TestClass]
public class InMemoryTaskRepositoryTests
{
    private InMemoryTaskRepository _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _sut = new InMemoryTaskRepository();
    }

    #region Create Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_NewTask_When_CreateIsCalled_Then_TaskIsAssignedNewGuid()
    {
        // Given
        var task = new TaskItem { Title = "New Task" };

        // When
        var created = _sut.Create(task);

        // Then
        created.Id.Should().NotBe(Guid.Empty);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_NewTask_When_CreateIsCalled_Then_CreatedAtIsSet()
    {
        // Given
        var task = new TaskItem { Title = "New Task" };
        var beforeCreate = DateTime.UtcNow;

        // When
        var created = _sut.Create(task);

        // Then
        created.CreatedAt.Should().BeOnOrAfter(beforeCreate);
        created.CreatedAt.Should().BeOnOrBefore(DateTime.UtcNow);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_NewTask_When_CreateIsCalled_Then_TaskCanBeRetrieved()
    {
        // Given
        var task = new TaskItem { Title = "Retrievable Task" };

        // When
        var created = _sut.Create(task);
        var retrieved = _sut.GetById(created.Id);

        // Then
        retrieved.Should().NotBeNull();
        retrieved!.Title.Should().Be("Retrievable Task");
    }

    #endregion

    #region GetAll Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_MultipleTasks_When_GetAllIsCalled_Then_TasksAreOrderedByCreatedAtDescending()
    {
        // Given
        var task1 = _sut.Create(new TaskItem { Title = "First Task" });
        Thread.Sleep(10); // Ensure different timestamps
        var task2 = _sut.Create(new TaskItem { Title = "Second Task" });
        Thread.Sleep(10);
        var task3 = _sut.Create(new TaskItem { Title = "Third Task" });

        // When
        var tasks = _sut.GetAll().ToList();

        // Then
        tasks.Should().HaveCount(3);
        tasks[0].Title.Should().Be("Third Task"); // Most recent first
        tasks[1].Title.Should().Be("Second Task");
        tasks[2].Title.Should().Be("First Task");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_NoTasks_When_GetAllIsCalled_Then_ReturnsEmptyList()
    {
        // Given
        // No tasks created

        // When
        var tasks = _sut.GetAll();

        // Then
        tasks.Should().BeEmpty();
    }

    #endregion

    #region GetById Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_GetByIdIsCalled_Then_ReturnsTask()
    {
        // Given
        var created = _sut.Create(new TaskItem { Title = "Find Me" });

        // When
        var found = _sut.GetById(created.Id);

        // Then
        found.Should().NotBeNull();
        found!.Id.Should().Be(created.Id);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_GetByIdIsCalled_Then_ReturnsNull()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var result = _sut.GetById(nonExistentId);

        // Then
        result.Should().BeNull();
    }

    #endregion

    #region Update Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_UpdateIsCalled_Then_TitleIsUpdated()
    {
        // Given
        var created = _sut.Create(new TaskItem { Title = "Original" });
        var updateTask = new TaskItem { Id = created.Id, Title = "Updated" };

        // When
        var updated = _sut.Update(updateTask);

        // Then
        updated.Should().NotBeNull();
        updated!.Title.Should().Be("Updated");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_UpdateIsCalled_Then_StatusIsUpdated()
    {
        // Given
        var created = _sut.Create(new TaskItem { Title = "Task", Status = TaskStatus.Pending });
        var updateTask = new TaskItem
        {
            Id = created.Id,
            Title = "Task",
            Status = TaskStatus.Completed
        };

        // When
        var updated = _sut.Update(updateTask);

        // Then
        updated!.Status.Should().Be(TaskStatus.Completed);
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_UpdateIsCalled_Then_ReturnsNull()
    {
        // Given
        var updateTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "Nonexistent"
        };

        // When
        var result = _sut.Update(updateTask);

        // Then
        result.Should().BeNull();
    }

    #endregion

    #region Delete Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_DeleteIsCalled_Then_ReturnsTrue()
    {
        // Given
        var created = _sut.Create(new TaskItem { Title = "To Delete" });

        // When
        var result = _sut.Delete(created.Id);

        // Then
        result.Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskExists_When_DeleteIsCalled_Then_TaskIsRemoved()
    {
        // Given
        var created = _sut.Create(new TaskItem { Title = "To Delete" });

        // When
        _sut.Delete(created.Id);
        var result = _sut.GetById(created.Id);

        // Then
        result.Should().BeNull();
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_TaskDoesNotExist_When_DeleteIsCalled_Then_ReturnsFalse()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var result = _sut.Delete(nonExistentId);

        // Then
        result.Should().BeFalse();
    }

    #endregion

    #region Thread Safety Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_ConcurrentCreates_When_MultipleThreadsCreateTasks_Then_AllTasksAreCreated()
    {
        // Given
        const int taskCount = 100;
        var tasks = new List<Task<TaskItem>>();

        // When
        for (int i = 0; i < taskCount; i++)
        {
            var index = i;
            tasks.Add(Task.Run(() => _sut.Create(new TaskItem { Title = $"Task {index}" })));
        }
        Task.WaitAll(tasks.ToArray());

        // Then
        var allTasks = _sut.GetAll().ToList();
        allTasks.Should().HaveCount(taskCount);
    }

    #endregion
}
