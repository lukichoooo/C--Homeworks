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

class Main
{
    public static void main(string[] args)
    {

    }


}