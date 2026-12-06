using ApproveHub.Core.Entities;

namespace ApproveHub.Core.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<IReadOnlyList<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
    void Add(Department department);
}