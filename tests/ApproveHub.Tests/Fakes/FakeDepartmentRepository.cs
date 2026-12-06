using ApproveHub.Core.Entities;
using ApproveHub.Core.Interfaces.Repositories;

namespace ApproveHub.Tests.Fakes;

public class FakeDepartmentRepository : IDepartmentRepository
{
    public List<Department> Items { get; } = [];

    public Task<IReadOnlyList<Department>> GetAllAsync()
    {
        IReadOnlyList<Department> sorted = Items.OrderBy(d => d.Name).ToList();
        return Task.FromResult(sorted);
    }

    public Task<Department?> GetByIdAsync(int id) =>
        Task.FromResult(Items.FirstOrDefault(d => d.Id == id));

    public Task<bool> NameExistsAsync(string name, int? excludeId = null) =>
        Task.FromResult(Items.Any(d =>
            d.Id != excludeId &&
            string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase)));

    public void Add(Department department)
    {
        department.Id = Items.Count == 0 ? 1 : Items.Max(d => d.Id) + 1;
        Items.Add(department);
    }
}