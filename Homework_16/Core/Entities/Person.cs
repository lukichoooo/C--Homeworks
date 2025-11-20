using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Enums;

namespace Core.Entities;

public class Person : IEquatable<Person>

{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public Roles Role { get; set; }
    public DateTime CreateDate { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string JobPosition { get; set; }
    public double Salary { get; set; }
    public double WorkExperience { get; set; }
    public Address PersonAddress { get; set; }

    public bool Equals(Person? other)
    {
        return Id == other.Id;
    }

    public int GetHashCode(object obj)

    {
        return Id.GetHashCode();
    }
}
