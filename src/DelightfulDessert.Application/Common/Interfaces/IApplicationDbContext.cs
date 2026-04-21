using DelightfulDessert.Domain.Entities;

namespace DelightfulDessert.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
