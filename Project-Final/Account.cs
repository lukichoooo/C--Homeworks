using MyProject.Exceptions;

class Account
{
    public AccountInfo Info { get; set; }
    public int PinCode { get; set; }
    public double BalanceGEL { get; set; }
    public double BalanceUSD { get; set; }
    public double BalanceEUR { get; set; }

    private Queue<Transaction> transactionsHistory = new Queue<Transaction>();

    public Account() { }

    public Account(AccountInfo accountInfo, int pinCode)
    {
        this.Info = accountInfo;
        this.PinCode = pinCode;
        this.BalanceGEL = 0;
        this.BalanceUSD = 0;
        this.BalanceEUR = 0;
    }

    public List<Transaction> GetTransactionsHistory()
    {
        return transactionsHistory.ToList();
    }

    public void Deposit(Transaction transaction)
    {
        AddTransaction(transaction);
        BalanceGEL += transaction.AmountGEL;
        BalanceUSD += transaction.AmountUSD;
        BalanceEUR += transaction.AmountEUR;
    }

    public void Withdraw(Transaction transaction)
    {
        if (transaction.AmountGEL > BalanceGEL || transaction.AmountUSD > BalanceUSD || transaction.AmountEUR > BalanceEUR)
            throw new InsufficientFundsException("Insufficient funds");
        AddTransaction(transaction);
        BalanceGEL -= transaction.AmountGEL;
        BalanceUSD -= transaction.AmountUSD;
        BalanceEUR -= transaction.AmountEUR;
    }

    private void AddTransaction(Transaction transaction)
    {
        transactionsHistory.Enqueue(transaction);
        if (transactionsHistory.Count > 5)
        {
            transactionsHistory.Dequeue();
        }
    }
}