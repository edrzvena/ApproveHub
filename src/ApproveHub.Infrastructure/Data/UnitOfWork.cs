using ApproveHub.Core.Interfaces.Repositories;

namespace ApproveHub.Infrastructure.Data;

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public Task SaveChangesAsync() => dbContext.SaveChangesAsync();
}