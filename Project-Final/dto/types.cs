record CardDetails(string CardNumber, string ExpirationDate, string CVC);
record AccountInfo(string FirstName, string LastName, CardDetails CardDetails);

public record Transaction
{
    public DateTime TransactionDate { get; init; } = DateTime.Now;
    public string TransactionType { get; init; }
    public double AmountGEL { get; init; }
    public double AmountUSD { get; init; }
    public double AmountEUR { get; init; }

    public Transaction(string type, double amountGEL = 0, double amountUSD = 0, double amountEUR = 0)
    {
        TransactionType = type;
        AmountGEL = amountGEL;
        AmountUSD = amountUSD;
        AmountEUR = amountEUR;
    }
}
