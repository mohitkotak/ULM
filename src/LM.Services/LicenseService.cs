using LM.Core.DTOs;
using LM.Core.Entities;
using LM.Infrastructure.Repositories;
using LM.Services.Interfaces;
using LM.Services.Models;
using AutoMapper;

namespace LM.Services
{
    public class LicenseService : ILicenseService
    {
        private readonly ILicenseRepository _repo;
        private readonly ILogRepository _logRepo;
        private readonly IMapper _mapper;

        public LicenseService(ILicenseRepository repo, ILogRepository logRepo, IMapper mapper)
        {
            _repo = repo;
            _logRepo = logRepo;
            _mapper = mapper;
        }

        public async Task CreateAsync(LicenseDto dto, string actor)
        {
            var entity = _mapper.Map<LicenseDetails>(dto);
            entity.LicenseId = Guid.NewGuid();
            entity.CreatedDate = DateTime.UtcNow;
            entity.CreatedBy = actor;
            await _repo.AddAsync(entity);
            await _repo.SaveChangesAsync();

            await _logRepo.AddAsync(new LogEntry { LogId = Guid.NewGuid(), Action = "Create", ActionBy = actor, CreatedDate = DateTime.UtcNow, NewChange = System.Text.Json.JsonSerializer.Serialize(dto)});
            await _logRepo.SaveChangesAsync();
        }

        public async Task<LicenseDto?> GetByIdAsync(Guid id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e is null ? null : _mapper.Map<LicenseDto>(e);
        }

        public async Task<LicenseDto?> GetByMachineKeyAsync(string machineKey)
        {
            var e = await _repo.GetByMachineKeyAsync(machineKey);
            return e is null ? null : _mapper.Map<LicenseDto>(e);
        }

        public async Task<PagedResult<LicenseDto>> QueryPagedAsync(int page, int pageSize, string? search)
        {
            var q = _repo.Query();
            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(l => l.EmailAddress.Contains(search) || l.Fname.Contains(search) || l.Lname.Contains(search));
            }
            var total = await Task.FromResult(q.Count());
            var items = q.OrderByDescending(l => l.CreatedDate).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return new PagedResult<LicenseDto>
            {
                TotalCount = total,
                Items = _mapper.Map<IEnumerable<LicenseDto>>(items)
            };
        }

        public async Task SoftDeleteAsync(Guid id, string actor)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return;
            e.IsDeleted = true;
            e.UpdatedBy = actor;
            e.UpdatedDate = DateTime.UtcNow;
            await _repo.UpdateAsync(e);
            await _repo.SaveChangesAsync();
            await _logRepo.AddAsync(new LogEntry { LogId = Guid.NewGuid(), Action = "Delete", ActionBy = actor, CreatedDate = DateTime.UtcNow, OldChange = System.Text.Json.JsonSerializer.Serialize(e)});
            await _logRepo.SaveChangesAsync();
        }

        public async Task UpdateAsync(LicenseDto dto, string actor)
        {
            var e = await _repo.GetByIdAsync(dto.LicenseId);
            if (e == null) return;
            var old = System.Text.Json.JsonSerializer.Serialize(e);
            e.Fname = dto.Fname;
            e.Lname = dto.Lname;
            e.EmailAddress = dto.EmailAddress;
            e.MachineKey = dto.MachineKey;
            e.IssueDate = dto.IssueDate;
            e.ExpiryDate = dto.ExpiryDate;
            e.UpdatedBy = actor;
            e.UpdatedDate = DateTime.UtcNow;
            await _repo.UpdateAsync(e);
            await _repo.SaveChangesAsync();
            await _logRepo.AddAsync(new LogEntry { LogId = Guid.NewGuid(), Action = "Update", ActionBy = actor, CreatedDate = DateTime.UtcNow, OldChange = old, NewChange = System.Text.Json.JsonSerializer.Serialize(e)});
            await _logRepo.SaveChangesAsync();
        }
    }
}