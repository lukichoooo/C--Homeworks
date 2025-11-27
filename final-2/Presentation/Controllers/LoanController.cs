using System.Security.Claims;
using Core.Dtos;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController(ILoanService service) : ControllerBase
    {
        private readonly ILoanService _service = service;

        [Authorize(Roles = "Accountant,Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLoanByIdAsync([FromRoute] int id)
            => Ok(await _service.GetLoanByIdAsync(id));

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateLoanAsync([FromBody] LoanDto dto)
            => Ok(await _service.UpdateLoanAsync(dto));

        [Authorize(Roles = "Accountant,Admin")]
        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetAllLoansByUserIdAsync([FromRoute] int id)
            => Ok(await _service.GetAllLoansByUserIdAsync(id));

        [Authorize]
        [HttpGet("user/me")]
        public async Task<IActionResult> GetAllLoansForCurrentUserAsync()
            => Ok(await _service.GetAllLoansByUserIdAsync(GetCurrentUserId()));

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateLoanForCurrentUserAsync([FromBody] LoanDto dto)
        {
            dto.UserId = GetCurrentUserId();
            return Ok(await _service.UpdateLoanAsync(dto));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateLoanAsync([FromBody] LoanDto dto)
        {
            dto.UserId = GetCurrentUserId();
            return Ok(await _service.CreateLoanAsync(dto));
        }

        private int GetCurrentUserId()
            => int.Parse(HttpContext.User.FindFirst("Id")!.Value);
    }
}
