using System.Text.Json;
using MyProject.Exceptions;

class Repository
{
    const string path = "./DB/";

    public Repository()
    {
        Directory.CreateDirectory(path);
    }


    public void AddAccount(Account acc)
    {
        string json = JsonSerializer.Serialize(acc);
        File.WriteAllText(path + acc.Info.CardDetails.CardNumber, json);
    }

    public bool ContainsAccount(string cardNumber)
    {
        return File.Exists(path + cardNumber);
    }

    public Account GetAccountByCardNumber(string cardNumber)
    {
        string json = File.ReadAllText(path + cardNumber);
        var account = JsonSerializer.Deserialize<Account>(json);
        if (account == null)
        {
            throw new InvalidDataException("Failed to deserialize account data.");
        }
        return account;
    }

    public void RemoveAccount(string cardNumber)
    {
        File.Delete(path + cardNumber);
    }
}