using Core.Dtos;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IPersonService personService, IAuthService authService)
    {
        _authService = authService;
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(PersonLoginDto personLoginDto)
    {
        string token = await _authService.Login(personLoginDto);
        return Ok(token);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(PersonRegisterDto personRegisterDto)
    {
        string token = await _authService.Register(personRegisterDto);
        return Ok(token);
    }
}
