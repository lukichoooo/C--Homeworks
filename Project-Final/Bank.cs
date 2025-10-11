class Bank
{
    // TODO: use files instead of collections
    Dictionary<CardDetails, Account> accounts = new Dictionary<CardDetails, Account>();
    Queue<Transaction> transactionsHistory = new Queue<Transaction>();

    public void AddAccount(CardDetails cardDetails, Account account)
    {
        if (accounts.ContainsKey(cardDetails))
            throw new ArgumentException("Account already exists.");
        accounts.Add(cardDetails, account);
    }

    public Account GetAccount(CardDetails cardDetails)
    {
        if (!accounts.ContainsKey(cardDetails))
            throw new ArgumentException("Account does not exist.");
        return accounts[cardDetails];
    }

    public void RemoveAccount(CardDetails cardDetails)
    {
        if (!accounts.ContainsKey(cardDetails))
            throw new ArgumentException("Account does not exist.");
        accounts.Remove(cardDetails);
    }
}