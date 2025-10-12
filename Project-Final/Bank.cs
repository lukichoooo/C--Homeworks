using MyProject.Exceptions;

class Bank
{
    // Keyed by card number for fast lookup
    private readonly Dictionary<string, Account> accountsByCard = new();
    private readonly Queue<Transaction> transactionsHistory = new();

    public void AddAccount(Account acc)
    {
        string cardNumber = acc.Info.CardDetails.CardNumber;

        if (accountsByCard.ContainsKey(cardNumber))
            throw new BankException("Account with this card number already exists.");

        accountsByCard[cardNumber] = acc;
    }

    public Account GetAccountByCardNumber(string cardNumber)
    {
        if (cardNumber == null || !accountsByCard.TryGetValue(cardNumber, out var acc))
            throw new BankException("Account does not exist.");
        return acc;
    }

    public void RemoveAccount(string cardNumber)
    {
        if (cardNumber == null || !accountsByCard.Remove(cardNumber))
            throw new BankException("Account does not exist.");
    }

    public void AddTransaction(Transaction transaction)
    {
        transactionsHistory.Enqueue(transaction);
    }

    public IEnumerable<Transaction> GetTransactionHistory()
    {
        return transactionsHistory.ToList();
    }
}
