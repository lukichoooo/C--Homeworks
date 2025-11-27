
public record Person(int Id, string FirstName, string LastName, int BirthYear, int CompanyId);
public record Job(int Id, string Company);
public class Program
{

    delegate void PrintPeople<T>(IEnumerable<T> eople);
    public static void Main(string[] args)
    {

        var people = new List<Person>

        {
            new Person(1,  "John",     "Joestar",      2006, 1),
            new Person(2,  "Alice",    "Aoifjaowjf",   30, 2),
            new Person(3,  "Robert",   "Miller",       22, 1),
            new Person(4,  "Emily",    "Stone",        19, 3),
            new Person(5,  "Michael",  "Hayes",        45, 2),
            new Person(6,  "Sophia",   "Klein",        27, 1),
            new Person(7,  "Daniel",   "Rivera",       33, 4),
            new Person(8,  "Olivia",   "Santos",       24, 3),
            new Person(9,  "Jacob",    "Turner",       38, 2),
            new Person(10, "Chloe",    "Fletcher",     29, 1),
            new Person(11, "Ethan",    "Kimura",       41, 4),
            new Person(12, "Hannah",   "Park",         18, 3),
            new Person(13, "Lucas",    "Wong",         34, 2),
            new Person(14, "Mia",      "Petrova",      20, 3),
            new Person(15, "Ryan",     "Baker",        50, 1),
        };


        List<Job> jobs = new List<Job>()
        {
            new Job(1, "Microsoft"),
            new Job(2, "Google")
        };

        var employees = from j in jobs
                        join p in people
                        on j.Id equals p.CompanyId
                        into employeeGroup
                        select new
                        {
                            CompanyName = j,
                            Employees = employeeGroup
                        };

        var res = employees.SelectMany(e => e.Employees);

        Console.WriteLine();


        PrintPeople myDel<typeof(res) > = (list) => list.ToList().ForEach(x => Console.WriteLine($"{x.FirstName} {x.LastName} works for {x.CompanyId}"));

        myDel(res);
    }
}
