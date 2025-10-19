// File: ECommerce.Application/Abstractions/IUnitOfWork.cs
namespace ECommerce.Application.Abstractions;

/// <summary>
/// Single save boundary for a use case (usually DbContext).
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
}
