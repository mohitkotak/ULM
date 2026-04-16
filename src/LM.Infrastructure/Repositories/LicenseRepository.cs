using LM.Core.Entities;
using LM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LM.Infrastructure.Repositories
{
    public class LicenseRepository : ILicenseRepository
    {
        private readonly ApplicationDbContext _db;
        public LicenseRepository(ApplicationDbContext db) { _db = db; }

        public async Task AddAsync(LicenseDetails license)
        {
            await _db.LicenseDetails.AddAsync(license);
        }

        public async Task DeleteAsync(LicenseDetails license)
        {
            license.IsDeleted = true;
            _db.LicenseDetails.Update(license);
            await Task.CompletedTask;
        }

        public IQueryable<LicenseDetails> Query() => _db.LicenseDetails.AsNoTracking();

        public async Task<LicenseDetails?> GetByIdAsync(Guid id)
        {
            return await _db.LicenseDetails.FirstOrDefaultAsync(l => l.LicenseId == id);
        }

        public async Task<LicenseDetails?> GetByMachineKeyAsync(string machineKey)
        {
            return await _db.LicenseDetails.FirstOrDefaultAsync(l => l.MachineKey == machineKey);
        }

        public async Task UpdateAsync(LicenseDetails license)
        {
            _db.LicenseDetails.Update(license);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}