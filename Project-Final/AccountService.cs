

using Microsoft.Extensions.Logging;
using MyProject.Exceptions;

class AccountService
{
    private readonly ILogger<AccountService> logger;
    private readonly Bank bank = new Bank();

    private Account? currentUser = null;

    public AccountService(ILogger<AccountService> logger)
    {
        this.logger = logger;
    }

    public void CreateAccount()
    {
        currentUser = null;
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
        int pinCode;
        int.TryParse(Console.ReadLine(), out pinCode);

        CardDetails cardDetails = new CardDetails(cardNumber, expirationDate, CVC);
        Account acc = new Account(new AccountInfo(firstName, lastName, cardDetails), pinCode);

        CreateAccountHelper(acc);
    }
    public void Login()
    {
        Console.WriteLine("Please enter your card number:");
        string cardNumber = Console.ReadLine();

        Console.WriteLine("Please enter your pin code:");
        int pinCode;
        int.TryParse(Console.ReadLine(), out pinCode);

        currentUser = GetAccountByCardNumber(cardNumber);

        if (currentUser != null && currentUser.PinCode == pinCode)
        {
            Console.WriteLine($"Welcome back, {currentUser.Info.FirstName} {currentUser.Info.LastName}!");
        }
        else
            Console.WriteLine("Invalid card number or pin code. Try again.");
    }

    public void Logout()
    {
        if (currentUser == null)
            Console.WriteLine("You are not logged in.");
        else currentUser = null;
    }

    public void MakeTransaction()
    {
        if (currentUser == null)
        {
            Console.WriteLine("Please enter your card number:");
            string cardNumber = Console.ReadLine();

            Console.WriteLine("Please enter your pin code:");
            int pinCode;
            int.TryParse(Console.ReadLine(), out pinCode);

            currentUser = GetAccountByCardNumber(cardNumber);

            if (currentUser == null || currentUser.PinCode != pinCode)
            {
                Console.WriteLine("Invalid card number or pin code. Try again.");
                return;
            }
        }

        Console.WriteLine("Please select an option:");
        Console.WriteLine("1. Deposit");
        Console.WriteLine("2. Withdraw");

        switch (Console.ReadLine())
        {
            case "1":
                PerformTransaction("Deposit");
                break;
            case "2":
                PerformTransaction("Withdraw");
                break;
            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    private void PerformTransaction(string type)
    {
        Console.WriteLine($"Select currency to {type.ToLower()}: 1-GEL, 2-USD, 3-EUR");
        string currency = Console.ReadLine();

        Console.WriteLine($"Please enter the amount to {type.ToLower()}:");
        if (!double.TryParse(Console.ReadLine(), out double amt))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        Transaction? t = currency switch
        {
            "1" => new Transaction(type, amt, 0, 0),
            "2" => new Transaction(type, 0, amt, 0),
            "3" => new Transaction(type, 0, 0, amt),
            _ => null
        };

        if (t == null)
        {
            Console.WriteLine("Invalid currency option.");
            return;
        }

        try
        {
            if (type == "Deposit")
                currentUser.Deposit(t);
            else
                currentUser.Withdraw(t);

            bank.UpdateAccount(currentUser);
        }
        catch (InsufficientFundsException ex)
        {
            logger.LogError(ex, "Insufficient funds.");
            Console.WriteLine(ex.Message);
        }
    }


    public void PrintHistory()
    {
        if (currentUser == null)
        {
            Console.WriteLine("You are not logged in.");
            return;
        }

        var history = currentUser.GetTransactionsHistory();

        if (history.Count == 0)
        {
            Console.WriteLine("No transactions found.");
            return;
        }

        Console.WriteLine("Transaction history:");
        foreach (var t in history)
        {
            Console.WriteLine($"{t.TransactionDate}: {t.TransactionType} — GEL {t.AmountGEL}, USD {t.AmountUSD}, EUR {t.AmountEUR}");
        }
    }

    public void PrintBalance()
    {
        if (currentUser == null)
        {
            Console.WriteLine("You are not logged in.");
            return;
        }

        Console.WriteLine($"Balance: GEL {currentUser.BalanceGEL}, USD {currentUser.BalanceUSD}, EUR {currentUser.BalanceEUR}");
    }


    public void ChangePin()
    {
        if (currentUser == null)
        {
            Console.WriteLine("You are not logged in.");
            return;
        }

        Console.WriteLine("Please enter your new pin code:");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int newPinCode))
        {
            Console.WriteLine("❌ Invalid input. PIN must be numeric.");
            return;
        }

        if (newPinCode < 1000 || newPinCode > 999999)
        {
            Console.WriteLine("❌ PIN code must be 4–6 digits.");
            return;
        }

        try
        {
            Account storedAccount = bank.GetAccountByCardNumber(currentUser.Info.CardDetails.CardNumber);
            currentUser.PinCode = storedAccount.PinCode = newPinCode;
            bank.UpdateAccount(storedAccount);

            Console.WriteLine("✅ PIN code changed successfully.");
        }
        catch (BankException e)
        {
            logger.LogError(e, "Failed to update PIN in the bank records.");
            Console.WriteLine("⚠️ Failed to update PIN in the bank database.");
        }
    }


    // Private Helper Methods


    private Account GetAccountByCardNumber(string cardNumber)
    {
        Account acc;
        try
        {
            acc = bank.GetAccountByCardNumber(cardNumber);
        }
        catch (BankException e)
        {
            logger.LogError(e, "Account lookup failed.");
            Console.WriteLine(e.Message);
            return null;
        }
        return acc;
    }
    private void CreateAccountHelper(Account acc)
    {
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
            bank.AddAccount(acc);
        }
        catch (BankException e)
        {
            logger.LogError(e, "Account creation failed.");
            Console.WriteLine(e.Message);
            return;
        }

        currentUser = acc;
        Console.WriteLine("Account created successfully.");
    }


    private void CheckAccountCredentials(Account account)
    {
        if (account == null || account.Info == null || account.Info.CardDetails == null)
            throw new BadCredentialsException("Missing account information.");

        var info = account.Info;
        var card = info.CardDetails;

        if (string.IsNullOrWhiteSpace(info.FirstName) || string.IsNullOrWhiteSpace(info.LastName))
            throw new BadCredentialsException("First name or last name cannot be empty.");

        if (string.IsNullOrWhiteSpace(card.CardNumber) || card.CardNumber.Length != 16)
            throw new BadCredentialsException("Card number must be 16 digits.");

        if (string.IsNullOrWhiteSpace(card.ExpirationDate) || card.ExpirationDate.Length != 5 || card.ExpirationDate[2] != '/')
            throw new BadCredentialsException("Expiration date must be in MM/YY format.");

        if (string.IsNullOrWhiteSpace(card.CVC) || card.CVC.Length != 3)
            throw new BadCredentialsException("CVC must be 3 digits.");

        if (account.PinCode < 1000 || account.PinCode > 999999)
            throw new BadCredentialsException("PIN code must be 4–6 digits.");

        Console.WriteLine("✅ Account credentials look valid.");
    }

}