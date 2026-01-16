using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskApi.DTOs;
using TaskStatus = TaskApi.Models.TaskStatus;

namespace TaskApi.Tests.Integration;

[TestClass]
public class TasksControllerTests
{
    private static WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    [ClassInitialize]
    public static void ClassInit(TestContext context)
    {
        _factory = new WebApplicationFactory<Program>();
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        _factory?.Dispose();
    }

    [TestInitialize]
    public void Setup()
    {
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _client?.Dispose();
    }

    #region GET /api/tasks Tests

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_ApiIsRunning_When_GetAllTasksIsCalled_Then_Returns200OK()
    {
        // Given
        // API is running (via WebApplicationFactory)

        // When
        var response = await _client.GetAsync("/api/tasks");

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_ApiIsRunning_When_GetAllTasksIsCalled_Then_ReturnsJsonArray()
    {
        // Given
        // API is running

        // When
        var response = await _client.GetAsync("/api/tasks");
        var content = await response.Content.ReadAsStringAsync();

        // Then
        content.Should().StartWith("[");
    }

    #endregion

    #region POST /api/tasks Tests

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_ValidTask_When_CreateTaskIsCalled_Then_Returns201Created()
    {
        // Given
        var request = new CreateTaskRequestDto("Integration Test Task", "Description");

        // When
        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_ValidTask_When_CreateTaskIsCalled_Then_ReturnsCreatedTask()
    {
        // Given
        var request = new CreateTaskRequestDto("New Task Title", "New Task Description");

        // When
        var response = await _client.PostAsJsonAsync("/api/tasks", request);
        var task = await response.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Then
        task.Should().NotBeNull();
        task!.Title.Should().Be("New Task Title");
        task.Description.Should().Be("New Task Description");
        task.Status.Should().Be(TaskStatus.Pending);
        task.Id.Should().NotBeEmpty();
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskWithEmptyTitle_When_CreateTaskIsCalled_Then_Returns400BadRequest()
    {
        // Given
        var request = new CreateTaskRequestDto("", "Description");

        // When
        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskWithWhitespaceTitle_When_CreateTaskIsCalled_Then_Returns400BadRequest()
    {
        // Given
        var request = new CreateTaskRequestDto("   ", null);

        // When
        var response = await _client.PostAsJsonAsync("/api/tasks", request);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region GET /api/tasks/{id} Tests

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskExists_When_GetByIdIsCalled_Then_ReturnsTask()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Task To Retrieve", null);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // When
        var response = await _client.GetAsync($"/api/tasks/{createdTask!.Id}");
        var task = await response.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        task!.Title.Should().Be("Task To Retrieve");
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskDoesNotExist_When_GetByIdIsCalled_Then_Returns404NotFound()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var response = await _client.GetAsync($"/api/tasks/{nonExistentId}");

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region PUT /api/tasks/{id} Tests

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskExists_When_UpdateIsCalled_Then_TaskIsUpdated()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Original Title", "Original Description");
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        var updateRequest = new UpdateTaskRequestDto("Updated Title", "Updated Description", TaskStatus.InProgress);

        // When
        var response = await _client.PutAsJsonAsync($"/api/tasks/{createdTask!.Id}", updateRequest);
        var updatedTask = await response.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        updatedTask!.Title.Should().Be("Updated Title");
        updatedTask.Description.Should().Be("Updated Description");
        updatedTask.Status.Should().Be(TaskStatus.InProgress);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskDoesNotExist_When_UpdateIsCalled_Then_Returns404NotFound()
    {
        // Given
        var nonExistentId = Guid.NewGuid();
        var updateRequest = new UpdateTaskRequestDto("Title", "Description", TaskStatus.Completed);

        // When
        var response = await _client.PutAsJsonAsync($"/api/tasks/{nonExistentId}", updateRequest);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region DELETE /api/tasks/{id} Tests

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskExists_When_DeleteIsCalled_Then_Returns204NoContent()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Task To Delete", null);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // When
        var response = await _client.DeleteAsync($"/api/tasks/{createdTask!.Id}");

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskExists_When_DeleteIsCalled_Then_TaskIsRemoved()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Task To Be Removed", null);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // When
        await _client.DeleteAsync($"/api/tasks/{createdTask!.Id}");
        var getResponse = await _client.GetAsync($"/api/tasks/{createdTask.Id}");

        // Then
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_TaskDoesNotExist_When_DeleteIsCalled_Then_Returns404NotFound()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var response = await _client.DeleteAsync($"/api/tasks/{nonExistentId}");

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region POST /api/tasks/{id}/status Tests

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_PendingTask_When_StatusUpdatedToInProgress_Then_TaskStatusChanges()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Task for Status Update", null);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        var statusRequest = new UpdateStatusRequestDto(TaskStatus.InProgress);

        // When
        var response = await _client.PostAsJsonAsync($"/api/tasks/{createdTask!.Id}/status", statusRequest);
        var updatedTask = await response.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Then
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        updatedTask!.Status.Should().Be(TaskStatus.InProgress);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_InProgressTask_When_StatusUpdatedToCompleted_Then_TaskIsMarkedDone()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Task to Complete", null);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // First update to InProgress
        await _client.PostAsJsonAsync($"/api/tasks/{createdTask!.Id}/status",
            new UpdateStatusRequestDto(TaskStatus.InProgress));

        // When - Update to Completed
        var response = await _client.PostAsJsonAsync($"/api/tasks/{createdTask.Id}/status",
            new UpdateStatusRequestDto(TaskStatus.Completed));
        var updatedTask = await response.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Then
        updatedTask!.Status.Should().Be(TaskStatus.Completed);
    }

    [TestMethod]
    [TestCategory("BDD")]
    [TestCategory("Integration")]
    public async Task Given_CompletedTask_When_StatusUpdatedToPending_Then_TaskIsMarkedNotDone()
    {
        // Given
        var createRequest = new CreateTaskRequestDto("Task to Reopen", null);
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", createRequest);
        var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Mark as completed first
        await _client.PostAsJsonAsync($"/api/tasks/{createdTask!.Id}/status",
            new UpdateStatusRequestDto(TaskStatus.Completed));

        // When - Reopen by setting to Pending
        var response = await _client.PostAsJsonAsync($"/api/tasks/{createdTask.Id}/status",
            new UpdateStatusRequestDto(TaskStatus.Pending));
        var updatedTask = await response.Content.ReadFromJsonAsync<TaskResponseDto>(JsonOptions);

        // Then
        updatedTask!.Status.Should().Be(TaskStatus.Pending);
    }

    #endregion
}
