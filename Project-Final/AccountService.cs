

using Microsoft.Extensions.Logging;
using MyProject.Exceptions;

class AccountService
{
    private readonly ILogger<AccountService> logger;
    private readonly Bank bank = new Bank();

    public AccountService(ILogger<AccountService> logger)
    {
        this.logger = logger;
    }




    private void CheckAccountCredentials(Account account)
    {
        if (account == null || account.info == null || account.info.cardDetails == null)
            throw new BadCredentialsException("Missing account information.");

        var info = account.info;
        var card = info.cardDetails;

        if (string.IsNullOrWhiteSpace(info.firstName) || string.IsNullOrWhiteSpace(info.lastName))
            throw new BadCredentialsException("First name or last name cannot be empty.");

        if (string.IsNullOrWhiteSpace(card.cardNumber) || card.cardNumber.Length != 16)
            throw new BadCredentialsException("Card number must be 16 digits.");

        if (string.IsNullOrWhiteSpace(card.expirationDate) || card.expirationDate.Length != 5 || card.expirationDate[2] != '/')
            throw new BadCredentialsException("Expiration date must be in MM/YY format.");

        if (string.IsNullOrWhiteSpace(card.CVC) || card.CVC.Length != 3)
            throw new BadCredentialsException("CVC must be 3 digits.");

        if (account.pinCode < 1000 || account.pinCode > 999999)
            throw new BadCredentialsException("PIN code must be 4–6 digits.");

        Console.WriteLine("✅ Account credentials look valid.");
    }


    public void CreateAccount()
    {
        Console.WriteLine("please enter your firstName!");
        string firstName = Console.ReadLine();

        Console.WriteLine("please enter your lastName!");
        string lastName = Console.ReadLine();

        Console.WriteLine("please enter your cardNumber!");
        string cardNumber = Console.ReadLine();

        Console.WriteLine("please enter your expirationDate!");
        string expirationDate = Console.ReadLine();

        Console.WriteLine("please enter your CVC!");
        string CVC = Console.ReadLine();

        Console.WriteLine("please enter your pinCode!");
        int pinCode = int.Parse(Console.ReadLine());

        CardDetails cardDetails = new CardDetails(cardNumber, expirationDate, CVC);
        Account acc = new Account(new AccountInfo(firstName, lastName, cardDetails), pinCode);

        try
        {
            CheckAccountCredentials(acc);
        }
        catch (BadCredentialsException e)
        {
            logger.LogError(e, "Account creation failed.");
            Console.WriteLine(e.Message);
            return;
        }

        try
        {
            bank.AddAccount(cardDetails, acc);
        }
        catch (ArgumentException e)
        {
            logger.LogError(e, "Account creation failed.");
            Console.WriteLine(e.Message);
            return;
        }

    }

    public void MakeTransaction()
    {
        throw new NotImplementedException();
    }
}