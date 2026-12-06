using ApproveHub.Core.Dtos;
using ApproveHub.Core.Entities;
using ApproveHub.Core.Exceptions;
using ApproveHub.Core.Interfaces.Repositories;
using ApproveHub.Core.Interfaces.Services;
using ApproveHub.Core.Mappers;

namespace ApproveHub.Core.Services;

public sealed class DepartmentService(
    IDepartmentRepository departments,
    IUnitOfWork unitOfWork) : IDepartmentService
{
    public const int MaxNameLength = 100;

    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync()
    {
        var list = await departments.GetAllAsync();
        return list.Select(d => d.ToDto()).ToList();
    }

    public async Task<DepartmentDto> GetByIdAsync(int id)
    {
        var department = await FindAsync(id);
        return department.ToDto();
    }

    public async Task<int> CreateAsync(string name)
    {
        var cleanName = await ValidateNameAsync(name, excludeId: null);

        var department = new Department { Name = cleanName };
        departments.Add(department);
        await unitOfWork.SaveChangesAsync();

        return department.Id;
    }

    public async Task RenameAsync(int id, string name)
    {
        var department = await FindAsync(id);
        department.Name = await ValidateNameAsync(name, excludeId: id);

        await unitOfWork.SaveChangesAsync();
    }

    public async Task SetActiveAsync(int id, bool isActive)
    {
        var department = await FindAsync(id);
        department.IsActive = isActive;

        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Department> FindAsync(int id)
    {
        var department = await departments.GetByIdAsync(id);
        return department ?? throw new NotFoundException("Departemen", id);
    }

    private async Task<string> ValidateNameAsync(string? name, int? excludeId)
    {
        var cleanName = name?.Trim() ?? string.Empty;

        if (cleanName.Length == 0)
            throw new BusinessException("Nama departemen wajib diisi.");

        if (cleanName.Length > MaxNameLength)
            throw new BusinessException($"Nama departemen maksimal {MaxNameLength} karakter.");

        if (await departments.NameExistsAsync(cleanName, excludeId))
            throw new BusinessException($"Departemen \"{cleanName}\" sudah ada.");

        return cleanName;
    }
}