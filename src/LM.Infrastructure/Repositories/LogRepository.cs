using LM.Core.Entities;
using LM.Infrastructure.Data;

namespace LM.Infrastructure.Repositories
{
    public class LogRepository : ILogRepository
    {
        private readonly ApplicationDbContext _db;
        public LogRepository(ApplicationDbContext db) { _db = db; }

        public async Task AddAsync(LogEntry entry)
        {
            await _db.Logs.AddAsync(entry);
        }

        public IQueryable<LogEntry> Query() => _db.Logs;

        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}