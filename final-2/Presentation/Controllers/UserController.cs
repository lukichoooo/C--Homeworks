using Core.Dtos;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserService service) : ControllerBase
    {
        private readonly IUserService _service = service;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserByIdAsync([FromRoute] int id)
            => Ok(await _service.GetUserByIdAsync(id));


        [AllowAnonymous]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsersAsync()
            => Ok(await _service.GetAllUsersAsync());


        [Authorize(Roles = "Accountant,Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateUserAsync([FromBody] UserDetails details)
            => Ok(await _service.UpdateUserDetailsAsync(details));

        [Authorize(Roles = "Accountant,Admin")]
        [HttpDelete("{email}")]
        public async Task<IActionResult> DeleteUserByEmailAsync([FromRoute] string email)
            => Ok(await _service.DeleteUserByEmailAsync(email));

    }
}
