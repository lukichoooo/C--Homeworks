using System;

public interface IVisitor { }

public class Visitor : IVisitor
{
    public int id { get; set; }
    public string name { get; set; }

    public Visitor(int id, string name)
    {
        this.id = id;
        this.name = name;
    }
}

public class VisitingInfo
{
    public Visitor visitor { get; set; }
    public DateTime time { get; set; }
}

public interface ICompany { }

public class Company : ICompany, IObserver<VisitingInfo>
{
    void IObserver<VisitingInfo>.OnCompleted()
    {
        throw new NotImplementedException();
    }

    void IObserver<VisitingInfo>.OnError(Exception error)
    {
        throw new NotImplementedException();
    }

    void OnNext(VisitingInfo value) { }

    void IObserver<VisitingInfo>.OnNext(VisitingInfo value)
    {
        OnNext(value);
    }
}
