using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Moq;
using TaskApi.Services;

namespace TaskApi.Tests.Services;

[TestClass]
public class ProfileServiceTests
{
    private Mock<IWebHostEnvironment> _mockEnv = null!;
    private ProfileService _sut = null!;
    private string _testWebRootPath = null!;

    [TestInitialize]
    public void Setup()
    {
        _testWebRootPath = Path.Combine(Path.GetTempPath(), "ProfileServiceTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testWebRootPath);

        _mockEnv = new Mock<IWebHostEnvironment>();
        _mockEnv.Setup(e => e.WebRootPath).Returns(_testWebRootPath);

        _sut = new ProfileService(_mockEnv.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (Directory.Exists(_testWebRootPath))
        {
            Directory.Delete(_testWebRootPath, recursive: true);
        }
    }

    #region GetImage Tests

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_NoProfileImageExists_When_GetImageIsCalled_Then_ReturnsNullImageUrl()
    {
        // Given
        // No uploads folder exists

        // When
        var result = _sut.GetImage();

        // Then
        result.Should().NotBeNull();
        result.ImageUrl.Should().BeNull();
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_ProfileImageExists_When_GetImageIsCalled_Then_ReturnsImageUrl()
    {
        // Given
        var uploadsFolder = Path.Combine(_testWebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolder);
        File.WriteAllText(Path.Combine(uploadsFolder, "profile.jpg"), "fake image");

        // When
        var result = _sut.GetImage();

        // Then
        result.Should().NotBeNull();
        result.ImageUrl.Should().Be("/uploads/profile.jpg");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public void Given_ProfileImageWithPngExtension_When_GetImageIsCalled_Then_ReturnsCorrectExtension()
    {
        // Given
        var uploadsFolder = Path.Combine(_testWebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolder);
        File.WriteAllText(Path.Combine(uploadsFolder, "profile.png"), "fake image");

        // When
        var result = _sut.GetImage();

        // Then
        result.ImageUrl.Should().Be("/uploads/profile.png");
    }

    #endregion

    #region UploadImage Tests

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_ValidJpegFile_When_UploadImageIsCalled_Then_FileIsSavedAndUrlReturned()
    {
        // Given
        var file = CreateMockFile("test.jpg", "image/jpeg", 1024);

        // When
        var result = await _sut.UploadImageAsync(file);

        // Then
        result.Should().NotBeNull();
        result.ImageUrl.Should().Be("/uploads/profile.jpg");
        File.Exists(Path.Combine(_testWebRootPath, "uploads", "profile.jpg")).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_ValidPngFile_When_UploadImageIsCalled_Then_FileIsSavedWithPngExtension()
    {
        // Given
        var file = CreateMockFile("test.png", "image/png", 2048);

        // When
        var result = await _sut.UploadImageAsync(file);

        // Then
        result.ImageUrl.Should().Be("/uploads/profile.png");
        File.Exists(Path.Combine(_testWebRootPath, "uploads", "profile.png")).Should().BeTrue();
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_ExistingProfileImage_When_NewImageIsUploaded_Then_OldImageIsDeleted()
    {
        // Given
        var uploadsFolder = Path.Combine(_testWebRootPath, "uploads");
        Directory.CreateDirectory(uploadsFolder);
        var oldImagePath = Path.Combine(uploadsFolder, "profile.jpg");
        File.WriteAllText(oldImagePath, "old image");

        var newFile = CreateMockFile("new.png", "image/png", 1024);

        // When
        await _sut.UploadImageAsync(newFile);

        // Then
        File.Exists(oldImagePath).Should().BeFalse("old profile image should be deleted");
        File.Exists(Path.Combine(uploadsFolder, "profile.png")).Should().BeTrue("new profile image should exist");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_NullFile_When_UploadImageIsCalled_Then_ThrowsArgumentException()
    {
        // Given
        IFormFile? file = null;

        // When
        Func<Task> act = async () => await _sut.UploadImageAsync(file!);

        // Then
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("No file uploaded");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_EmptyFile_When_UploadImageIsCalled_Then_ThrowsArgumentException()
    {
        // Given
        var file = CreateMockFile("empty.jpg", "image/jpeg", 0);

        // When
        Func<Task> act = async () => await _sut.UploadImageAsync(file);

        // Then
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("No file uploaded");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_NonImageFile_When_UploadImageIsCalled_Then_ThrowsArgumentException()
    {
        // Given
        var file = CreateMockFile("document.pdf", "application/pdf", 1024);

        // When
        Func<Task> act = async () => await _sut.UploadImageAsync(file);

        // Then
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("Only image files are allowed");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_FileExceeds5MB_When_UploadImageIsCalled_Then_ThrowsArgumentException()
    {
        // Given
        var file = CreateMockFile("large.jpg", "image/jpeg", 6 * 1024 * 1024); // 6MB

        // When
        Func<Task> act = async () => await _sut.UploadImageAsync(file);

        // Then
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("File size must be less than 5MB");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_FileExactly5MB_When_UploadImageIsCalled_Then_FileIsAccepted()
    {
        // Given
        var file = CreateMockFile("exact5mb.jpg", "image/jpeg", 5 * 1024 * 1024); // Exactly 5MB

        // When
        var result = await _sut.UploadImageAsync(file);

        // Then
        result.Should().NotBeNull();
        result.ImageUrl.Should().Be("/uploads/profile.jpg");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_GifFile_When_UploadImageIsCalled_Then_FileIsAccepted()
    {
        // Given
        var file = CreateMockFile("animation.gif", "image/gif", 1024);

        // When
        var result = await _sut.UploadImageAsync(file);

        // Then
        result.ImageUrl.Should().Be("/uploads/profile.gif");
    }

    [TestMethod]
    [TestCategory("BDD")]
    public async Task Given_WebpFile_When_UploadImageIsCalled_Then_FileIsAccepted()
    {
        // Given
        var file = CreateMockFile("modern.webp", "image/webp", 1024);

        // When
        var result = await _sut.UploadImageAsync(file);

        // Then
        result.ImageUrl.Should().Be("/uploads/profile.webp");
    }

    #endregion

    #region Helper Methods

    private static IFormFile CreateMockFile(string fileName, string contentType, long length)
    {
        var mock = new Mock<IFormFile>();
        var content = length > 0 ? new byte[length] : Array.Empty<byte>();
        var stream = new MemoryStream(content);

        mock.Setup(f => f.FileName).Returns(fileName);
        mock.Setup(f => f.ContentType).Returns(contentType);
        mock.Setup(f => f.Length).Returns(length);
        mock.Setup(f => f.OpenReadStream()).Returns(stream);
        mock.Setup(f => f.CopyToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .Returns<Stream, CancellationToken>((s, _) => stream.CopyToAsync(s));

        return mock.Object;
    }

    #endregion
}
