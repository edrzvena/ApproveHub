using ApproveHub.Core.Entities;
using ApproveHub.Core.Interfaces.Repositories;
using ApproveHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ApproveHub.Infrastructure.Repositories;

public sealed class DepartmentRepository(AppDbContext dbContext) : IDepartmentRepository
{
    public async Task<IReadOnlyList<Department>> GetAllAsync() =>
        await dbContext.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .ToListAsync();

    public Task<Department?> GetByIdAsync(int id) =>
        dbContext.Departments.FirstOrDefaultAsync(d => d.Id == id);

    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        dbContext.Departments.AnyAsync(d =>
            d.Name == name &&
            (excludeId == null || d.Id != excludeId));

    public void Add(Department department) =>
        dbContext.Departments.Add(department);
}