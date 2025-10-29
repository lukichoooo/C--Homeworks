

interface IFinanceOperations
{
    double CalculateLoanPercent(int month, double AmountPerMonth);
    bool CheckUserHistory();
}

class Bank : IFinanceOperations
{
    public double CalculateLoanPercent(int month, double AmountPerMonth)
    {
        return AmountPerMonth * 0.05;
    }

    public bool CheckUserHistory()
    {
        return Main_2.random.Next(0, 2) == 1;
    }
}

class MicroFinance : IFinanceOperations
{
    public double CalculateLoanPercent(int month, double AmountPerMonth)
    {
        return AmountPerMonth * 0.1 + 4 * month;
    }

    public bool CheckUserHistory()
    {
        return true;
    }
}

class Main_2
{

    public static Random random = new Random();

    static void Main(string[] args)
    {
        Bank bank = new Bank();
        MicroFinance microFinance = new MicroFinance();

        Console.WriteLine(bank.CheckUserHistory());
        Console.WriteLine(bank.CalculateLoanPercent(10, 1000));
        Console.WriteLine(microFinance.CheckUserHistory());
        Console.WriteLine(microFinance.CalculateLoanPercent(10, 1000));
    }
}