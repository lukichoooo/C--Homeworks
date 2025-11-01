using Core.Entities;

namespace Core.Dtos;

public record PersonCreateDto(
    DateTime CreateDate,
    string FirstName,
    string LastName,
    String JobPosition,
    double Salary,
    double WorkExperience,
    Address PersonAddress
);

public class PersonDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
