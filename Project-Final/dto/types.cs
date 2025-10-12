public record CardDetails
{
    public string CardNumber { get; init; }
    public string ExpirationDate { get; init; }
    public string CVC { get; init; }

    public CardDetails() { }

    public CardDetails(string cardNumber, string expirationDate, string cvc)
    {
        CardNumber = cardNumber;
        ExpirationDate = expirationDate;
        CVC = cvc;
    }
}

public record AccountInfo
{
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public CardDetails CardDetails { get; init; }

    public AccountInfo() { }

    public AccountInfo(string firstName, string lastName, CardDetails cardDetails)
    {
        FirstName = firstName;
        LastName = lastName;
        CardDetails = cardDetails;
    }
}

public record Transaction
{
    public DateTime TransactionDate { get; init; } = DateTime.Now;
    public string TransactionType { get; init; }
    public double AmountGEL { get; init; }
    public double AmountUSD { get; init; }
    public double AmountEUR { get; init; }

    public Transaction() { }
    public Transaction(string type, double amountGEL = 0, double amountUSD = 0, double amountEUR = 0)
    {
        TransactionType = type;
        AmountGEL = amountGEL;
        AmountUSD = amountUSD;
        AmountEUR = amountEUR;
    }
}
