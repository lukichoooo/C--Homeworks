interface IStock : IObservable<StockNotification>
{
    public int Id { get; set; }
    public int Price { get; set; }
    public string Name { get; set; }

    public void Unsubscribe(IObserver<StockNotification> observer);
    public void NotifySubscribers(StockNotification notification);
    public void UpdatePrice(int price);
}

interface IInvestor : IObserver<StockNotification>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Balance { get; set; }
}

record StockNotification(int Id, int Price, string Name, DateTime time);

class StockUnsubscribee : IDisposable
{
    private IStock _observable;
    private IObserver<StockNotification> _observer;

    public StockUnsubscribee(IStock observable, IObserver<StockNotification> observer)
    {
        _observable = observable;
        _observer = observer;
    }

    public void Dispose()
    {
        _observable.Unsubscribe(_observer);
        _observer = null;
        _observable = null;
    }
}

class Stock : IStock
{
    private HashSet<IObserver<StockNotification>> _observers =
        new HashSet<IObserver<StockNotification>>();

    public int Id { get; set; }
    public int Price { get; set; }
    public string Name { get; set; }

    public Stock(int price, string name)
    {
        Id = Guid.NewGuid().GetHashCode();
        Price = price;
        Name = name;
    }

    public IDisposable Subscribe(IObserver<StockNotification> observer)
    {
        _observers.Add(observer);

        return new StockUnsubscribee(this, observer);
    }

    public void Unsubscribe(IObserver<StockNotification> observer)
    {
        _observers.Remove(observer);
    }

    public void NotifySubscribers(StockNotification notification)
    {
        foreach (var observer in _observers)
            observer.OnNext(notification);
    }

    public void UpdatePrice(int price)
    {
        Price = price;
        NotifySubscribers(new StockNotification(Id, Price, Name, DateTime.Now));
    }

    public void Complete()
    {
        foreach (var observer in _observers)
            observer.OnCompleted();
        _observers.Clear();
    }
}

class Investor : IInvestor
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Balance { get; set; }

    public Investor(string name, int balance)
    {
        Id = Guid.NewGuid().GetHashCode();
        Name = name;
        Balance = balance;
    }

    public void OnCompleted()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine(
            $"Investor {Name} unsubscribed form the stock, and current balance is {Balance}"
        );
        Console.WriteLine();
    }

    public void OnError(Exception error)
    {
        throw new NotImplementedException();
    }

    public void OnNext(StockNotification notification)
    {
        if (notification.Price > Balance)
            return;

        if (notification.Price < 100)
            buy(notification);
        else
            sell(notification);
    }

    private void buy(StockNotification notification)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Balance -= notification.Price;
        Console.WriteLine($"Stock Id = {notification} was sold now you have {Balance}");
    }

    private void sell(StockNotification notification)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Balance += notification.Price;
        Console.WriteLine($"Stock Id = {notification} was sold now you have {Balance}");
    }
}

public class Program
{
    static void Main(string[] args)
    {
        IStock stock = new Stock(100, "Tesla");
        IInvestor investor = new Investor("John", 1000);

        stock.Subscribe(investor);
        stock.UpdatePrice(50);
        stock.UpdatePrice(150);
        stock.UpdatePrice(200);
        stock.UpdatePrice(50);
        stock.UpdatePrice(1000);

        stock.Unsubscribe(investor);
    }
}
