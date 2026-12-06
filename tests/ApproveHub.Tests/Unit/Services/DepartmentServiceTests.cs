using ApproveHub.Core.Entities;
using ApproveHub.Core.Exceptions;
using ApproveHub.Core.Services;
using ApproveHub.Tests.Fakes;

namespace ApproveHub.Tests.Unit.Services;

public class DepartmentServiceTests
{
    private readonly FakeDepartmentRepository _repository = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly DepartmentService _service;

    public DepartmentServiceTests()
    {
        _service = new DepartmentService(_repository, _unitOfWork);
    }

    // ---------- CreateAsync ----------

    [Fact]
    public async Task CreateAsync_ValidName_AddsActiveDepartmentAndSaves()
    {
        // Act
        var id = await _service.CreateAsync("Finance");

        // Assert
        var saved = Assert.Single(_repository.Items);
        Assert.Equal(id, saved.Id);
        Assert.Equal("Finance", saved.Name);
        Assert.True(saved.IsActive);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_NameWithSpaces_IsTrimmed()
    {
        await _service.CreateAsync("   Human Resources   ");

        Assert.Equal("Human Resources", _repository.Items[0].Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_EmptyName_ThrowsAndSavesNothing(string name)
    {
        var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAsync(name));

        Assert.Equal("Nama departemen wajib diisi.", ex.Message);
        Assert.Empty(_repository.Items);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_NameTooLong_Throws()
    {
        var tooLong = new string('A', DepartmentService.MaxNameLength + 1);

        await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAsync(tooLong));

        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task CreateAsync_DuplicateNameDifferentCase_Throws()
    {
        // Arrange
        _repository.Items.Add(new Department { Id = 1, Name = "Finance" });

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BusinessException>(() => _service.CreateAsync("finance"));

        Assert.Contains("sudah ada", ex.Message);
        Assert.Single(_repository.Items);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    // ---------- RenameAsync ----------

    [Fact]
    public async Task RenameAsync_ValidName_UpdatesAndSaves()
    {
        _repository.Items.Add(new Department { Id = 1, Name = "Fin" });

        await _service.RenameAsync(1, "Finance");

        Assert.Equal("Finance", _repository.Items[0].Name);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task RenameAsync_KeepsOwnName_IsAllowed()
    {
        _repository.Items.Add(new Department { Id = 1, Name = "Finance" });

        await _service.RenameAsync(1, "Finance");

        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task RenameAsync_ToNameOfAnotherDepartment_Throws()
    {
        _repository.Items.Add(new Department { Id = 1, Name = "Finance" });
        _repository.Items.Add(new Department { Id = 2, Name = "IT" });

        await Assert.ThrowsAsync<BusinessException>(() => _service.RenameAsync(2, "Finance"));

        Assert.Equal("IT", _repository.Items[1].Name);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task RenameAsync_UnknownId_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.RenameAsync(99, "Finance"));
    }

    // ---------- SetActiveAsync ----------

    [Fact]
    public async Task SetActiveAsync_False_DeactivatesAndSaves()
    {
        _repository.Items.Add(new Department { Id = 1, Name = "Finance", IsActive = true });

        await _service.SetActiveAsync(1, false);

        Assert.False(_repository.Items[0].IsActive);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    // ---------- GetAllAsync / GetByIdAsync ----------

    [Fact]
    public async Task GetAllAsync_ReturnsDtosSortedByName()
    {
        _repository.Items.Add(new Department { Id = 1, Name = "IT" });
        _repository.Items.Add(new Department { Id = 2, Name = "Finance", IsActive = false });

        var result = await _service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Finance", result[0].Name);
        Assert.False(result[0].IsActive);
        Assert.Equal("IT", result[1].Name);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ThrowsNotFound()
    {
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(99));

        Assert.Equal("Departemen dengan id 99 tidak ditemukan.", ex.Message);
    }
}