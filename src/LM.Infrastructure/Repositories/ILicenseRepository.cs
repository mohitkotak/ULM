using LM.Core.Entities;

namespace LM.Infrastructure.Repositories
{
    public interface ILicenseRepository
    {
        Task<LicenseDetails?> GetByIdAsync(Guid id);
        Task<LicenseDetails?> GetByMachineKeyAsync(string machineKey);
        Task AddAsync(LicenseDetails license);
        Task UpdateAsync(LicenseDetails license);
        Task DeleteAsync(LicenseDetails license);
        IQueryable<LicenseDetails> Query();
        Task SaveChangesAsync();
    }
}