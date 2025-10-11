using MyProject.Exceptions;

class Account
{
    public AccountInfo info { get; set; }
    public int pinCode { get; set; }
    public double balanceGEL { get; set; }
    public double balanceUSD { get; set; }
    public double balanceEUR { get; set; }

    private Queue<Transaction> transactionsHistory = new Queue<Transaction>();


    public Account(AccountInfo accountInfo, int pinCode)
    {
        this.info = accountInfo;
        this.pinCode = pinCode;
        this.balanceGEL = 0;
        this.balanceUSD = 0;
        this.balanceEUR = 0;
    }



    public List<Transaction> GetTransactionsHistory()
    {
        return transactionsHistory.ToList();
    }

    public void Deposit(Transaction transaction)
    {
        AddTransaction(transaction);
        balanceGEL += transaction.amountGEL;
        balanceUSD += transaction.amountUSD;
        balanceEUR += transaction.amountEUR;
    }

    public void Withdraw(Transaction transaction)
    {
        if (transaction.amountGEL > balanceGEL || transaction.amountUSD > balanceUSD || transaction.amountEUR > balanceEUR)
            throw new InsufficientFundsException("Insufficient funds");
        AddTransaction(transaction);
        balanceGEL -= transaction.amountGEL;
        balanceUSD -= transaction.amountUSD;
        balanceEUR -= transaction.amountEUR;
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