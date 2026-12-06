namespace ApproveHub.Core.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}