using LM.Core.DTOs;
using LM.Services.Models;

namespace LM.Services.Interfaces
{
    public interface ILicenseService
    {
        Task<LicenseDto?> GetByIdAsync(Guid id);
        Task<LicenseDto?> GetByMachineKeyAsync(string machineKey);
        Task<PagedResult<LicenseDto>> QueryPagedAsync(int page, int pageSize, string? search);
        Task CreateAsync(LicenseDto dto, string actor);
        Task UpdateAsync(LicenseDto dto, string actor);
        Task SoftDeleteAsync(Guid id, string actor);
    }
}