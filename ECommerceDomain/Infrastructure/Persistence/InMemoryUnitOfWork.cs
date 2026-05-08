using ECommerceDomain.Application.Abstractions;

namespace ECommerceDomain.Infrastructure.Persistence;

public class InMemoryUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(0);
    }
}
