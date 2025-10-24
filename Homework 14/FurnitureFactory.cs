
interface IFurnitureFactory
{
    IChair CreateChair();
    ITable CreateTable();
    ISofa CreateSofa();
}

public class VictorianFurnitureFactory : IFurnitureFactory
{
    public IChair CreateChair()
    {
        return new VictorianChair();
    }
    public ITable CreateTable()
    {
        return new VictorianTable();
    }

    public ISofa CreateSofa()
    {
        return new VictorianSofa();
    }
}
public class ModernFurnitureFactory : IFurnitureFactory
{
    public IChair CreateChair()
    {
        return new ModernChair();
    }
    public ITable CreateTable()
    {
        return new ModernTable();
    }

    public ISofa CreateSofa()
    {
        return new ModernSofa();
    }
}

public interface IChair
{
    bool hasLegs();
    void sitOn();
}
public class VictorianChair : IChair
{
    public bool hasLegs()
    {
        return true;
    }
    public void sitOn()
    {
        Console.WriteLine("Sit on Victorian chair");
    }
}

public class ModernChair : IChair
{
    public bool hasLegs()
    {
        return true;
    }
    public void sitOn()
    {
        Console.WriteLine("Sit on modern chair");
    }
}

public interface ITable
{
    public bool hasLegs();
    public void sitAt();
}

public class VictorianTable : ITable
{
    public bool hasLegs()
    {
        return true;
    }
    public void sitAt()
    {
        Console.WriteLine("Sit on Victorian table");
    }
}
public class ModernTable : ITable
{
    public bool hasLegs()
    {
        return true;
    }
    public void sitAt()
    {
        Console.WriteLine("Sit at modern Table");
    }
}
public interface ISofa
{
    public bool hasLegs();
    public void sitOn();
}

public class VictorianSofa : ISofa
{
    public bool hasLegs()
    {
        return true;
    }
    public void sitOn()
    {
        Console.WriteLine("Sit on Victorian sofa");
    }
}

public class ModernSofa : ISofa
{
    public bool hasLegs()
    {
        return true;
    }
    public void sitOn()
    {
        Console.WriteLine("Sit on modern sofa");
    }
}