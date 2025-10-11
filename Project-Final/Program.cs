using Microsoft.Extensions.Logging;

class MainClass
{
    public static void Main(string[] args)
    {
        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        ILogger<AccountService> logger_AccountService = loggerFactory.CreateLogger<AccountService>();
        AccountService accountService = new AccountService(logger_AccountService);

        bool exit = false;
        while (exit == false)
        {
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. Create an account");
            Console.WriteLine("2. Make a transaction");
            Console.WriteLine("3. Exit");

            switch (Console.ReadLine())
            {
                case "1":
                    accountService.CreateAccount();
                    break;
                case "2":
                    accountService.MakeTransaction();
                    break;
                case "3":
                    Console.WriteLine("Goodbye!");
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option, Try Again");
                    break;
            }
        }
    }
}