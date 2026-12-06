using StudyMind.Application.Abstractions.Persistence;

namespace StudyMind.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly StudyMindDbContext _dbContext;

    public UnitOfWork(StudyMindDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}