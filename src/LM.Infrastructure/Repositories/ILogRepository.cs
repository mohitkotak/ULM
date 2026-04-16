using LM.Core.Entities;

namespace LM.Infrastructure.Repositories
{
    public interface ILogRepository
    {
        Task AddAsync(LogEntry entry);
        IQueryable<LogEntry> Query();
        Task SaveChangesAsync();
    }
}