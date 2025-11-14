using Core.Entities;
using Core.Enums;

namespace Core.Dtos;

public class PersonDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public record PersonRegisterDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    Roles Role,
    String JobPosition,
    double Salary,
    double WorkExperience,
    Address PersonAddress
);

public record PersonLoginDto(
    string Email,
    string Password
        );
