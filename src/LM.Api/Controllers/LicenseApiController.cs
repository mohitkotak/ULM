using Microsoft.AspNetCore.Mvc;
using LM.Services.Interfaces;
using LM.Core.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace LM.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LicenseApiController : ControllerBase
    {
        private readonly ILicenseService _service;
        public LicenseApiController(ILicenseService service) { _service = service; }

        [HttpGet("validate/{machineKey}")]
        [AllowAnonymous]
        public async Task<IActionResult> Validate(string machineKey)
        {
            var res = await _service.GetByMachineKeyAsync(machineKey);
            if (res == null) return NotFound(new { message = "License not found" });
            return Ok(res);
        }

        [HttpPost("sync")]
        [Authorize]
        public async Task<IActionResult> Sync([FromBody]LicenseDto dto)
        {
            var existing = await _service.GetByMachineKeyAsync(dto.MachineKey);
            if (existing == null)
            {
                await _service.CreateAsync(dto, User?.Identity?.Name ?? "api");
                return CreatedAtAction(nameof(Validate), new { machineKey = dto.MachineKey }, dto);
            }
            else
            {
                await _service.UpdateAsync(dto, User?.Identity?.Name ?? "api");
                return Ok(dto);
            }
        }

        [HttpGet("status/{machineKey}")]
        [Authorize]
        public async Task<IActionResult> Status(string machineKey)
        {
            var res = await _service.GetByMachineKeyAsync(machineKey);
            if (res == null) return NotFound();
            return Ok(new { status = res.Status, expiry = res.ExpiryDate });
        }
    }
}