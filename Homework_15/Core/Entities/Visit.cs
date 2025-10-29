namespace Core.Entities;

public class Visit
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Doctor { get; set; }
    public required DateTime Time { get; set; }

    public Visit() { }

    public Visit(string firstName, string lastName, string doctor, DateTime time)
    {
        FirstName = firstName;
        LastName = lastName;
        Doctor = doctor;
        Time = time;
    }

    public override string? ToString()
    {
        return $"{FirstName} {LastName}, Doctor: {Doctor} Time: {Time}";
    }
}
