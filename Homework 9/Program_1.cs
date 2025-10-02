class Company
{
    bool isForeign { get; set; }

    public Company(bool isForeign)
    {
        this.isForeign = isForeign;
    }
    public double GetBudget(double budget)
    {
        return budget * (isForeign ? 0.05 : 0.18);
    }
}

class Employee
{
    public string name { get; set; }
    public string surname { get; set; }
    public int age { get; set; }
    public string position { get; set; }
    public int[] weekHours = new int[7];

    public double HourlyPay()
    {
        return this.position switch
        {
            "developer" => 40,
            "tester" => 30,
            "manager" => 40,
            _ => 10
        };
    }

    public double AverageDailySalary()
    {
        return weekHours.Average() * this.HourlyPay();
    }

    public double EmployeeSalaryInWeek()
    {
        double hourlyPay = this.HourlyPay();

        double total = weekHours
            .Select((hours, index) =>
            {
                double dailyPay = hours <= 8
                    ? hours * hourlyPay
                    : 8 * hourlyPay + (hours - 8) * (hourlyPay + 5);

                double multiplier = (index >= 5 ? 2 : 1);

                return dailyPay * multiplier;
            })
            .Sum();

        return weekHours.Sum() > 50 ? total * 1.2 : total;
    }
}



class MainClass1
{
    public static void Main(string[] args)
    {
        Company foreign = new Company(true);
        Company local = new Company(false);

        Console.WriteLine("Company Tests:");
        Console.WriteLine($"Foreign company budget for 1000: {foreign.GetBudget(1000)}"); // Expected 50
        Console.WriteLine($"Local company budget for 1000: {local.GetBudget(1000)}"); // Expected 180
        Console.WriteLine();

        Employee dev = new Employee
        {
            name = "John",
            surname = "Doe",
            age = 30,
            position = "developer",
            weekHours = new int[] { 8, 8, 8, 8, 8, 0, 0 }
        };

        Employee tester = new Employee
        {
            name = "Jane",
            surname = "Smith",
            age = 28,
            position = "tester",
            weekHours = new int[] { 10, 10, 10, 10, 10, 5, 5 }
        };

        Console.WriteLine("Employee Tests:");
        Console.WriteLine($"{dev.name} hourly pay: {dev.HourlyPay()}");
        Console.WriteLine($"{dev.name} average daily salary: {dev.AverageDailySalary()}");
        Console.WriteLine($"{dev.name} weekly salary: {dev.EmployeeSalaryInWeek()}");

        Console.WriteLine($"{tester.name} hourly pay: {tester.HourlyPay()}");
        Console.WriteLine($"{tester.name} average daily salary: {tester.AverageDailySalary()}");
        Console.WriteLine($"{tester.name} weekly salary: {tester.EmployeeSalaryInWeek()}");
    }

}