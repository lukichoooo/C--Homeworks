using MyProject.Exceptions;

class Bank
{
    private readonly Repository repo;

    public Bank()
    {
        repo = new Repository();
    }

    public void AddAccount(Account acc)
    {
        string cardNumber = acc.Info.CardDetails.CardNumber;

        if (repo.ContainsAccount(cardNumber))
            throw new BankException("Account with this card number already exists.");

        repo.AddAccount(acc);
    }

    public Account GetAccountByCardNumber(string cardNumber)
    {
        if (cardNumber == null || !repo.ContainsAccount(cardNumber))
            throw new BankException("Account does not exist.");
        return repo.GetAccountByCardNumber(cardNumber);
    }

    public void RemoveAccount(string cardNumber)
    {
        if (cardNumber == null || !repo.ContainsAccount(cardNumber))
            throw new BankException("Account does not exist.");

        repo.RemoveAccount(cardNumber);
    }

    internal void UpdateAccount(Account storedAccount)
    {
        repo.AddAccount(storedAccount);
    }
}
