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
            Console.WriteLine("3. Login");
            Console.WriteLine("4. Logout");
            Console.WriteLine("5. Print history");
            Console.WriteLine("6. Change pin");
            Console.WriteLine("7. Exit");

            switch (Console.ReadLine())
            {
                case "1":
                    accountService.CreateAccount();
                    break;
                case "2":
                    accountService.Login();
                    break;
                case "3":
                    accountService.Logout();
                    break;
                case "4":
                    accountService.MakeTransaction();
                    break;
                case "5":
                    accountService.PrintHistory();
                    break;
                case "6":
                    accountService.ChangePin();
                    break;
                case "7":
                    Console.WriteLine("Goodbye! Logging you out...");
                    accountService.Logout();
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option, Try Again");
                    break;
            }
        }
    }
}