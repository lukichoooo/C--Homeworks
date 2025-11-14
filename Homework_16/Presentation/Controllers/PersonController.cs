using Core.Dtos;
using Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    private readonly IPersonService _personService;

    public PersonController(IPersonService personService)
    {
        _personService = personService;
    }

    // [HttpPost]
    // public async Task<IActionResult> AddPerson([FromBody] PersonRegisterDto person)
    // {
    //     var created = await _personService.CreateAsync(person);
    //     return Ok(created);
    // }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<IActionResult> UpdatePerson([FromBody] PersonDto person)
    {
        var updated = await _personService.UpdateAsync(person);
        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(int id)
    {
        var deleted = await _personService.DeleteAsync(id);
        return Ok(deleted);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPersonById(int id)
    {
        var person = await _personService.GetByIdAsync(id);
        return Ok(person);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllPersons()
    {
        var people = await _personService.GetAllAsync();
        return Ok(people);
    }

    [HttpGet("filtered")]
    public async Task<IActionResult> GetFiltered(
        [FromQuery] string country,
        [FromQuery] string city
    )
    {
        var people = await _personService.GetFilteredAsync(country, city);
        return Ok(people);
    }
}
