
class BaseStudent
{
    public string name { get; set; }

    virtual public void Study()
    {
        Console.WriteLine($"{name} is studying");
    }

    public void Read()
    {
        Console.WriteLine($"{name} is reading");
    }

    public void Write()
    {
        Console.WriteLine($"{name} is writing");
    }

    public void Relax()
    {
        Console.WriteLine($"{name} is relaxing");
    }

}

class GoodStudent : BaseStudent
{
    override public void Study()
    {
        Console.WriteLine($"{name} is studying very hard");
    }
}

class LazyStudent : BaseStudent
{
    override public void Study()
    {
        Console.WriteLine($"{name} is refusing to study ;< (he will never be a programmer (it's soo over))");
    }
}


class MainClass3
{

    public static void Main(string[] args)
    {
        BaseStudent s = new BaseStudent { name = "Alice" };
        s.Study();
        s.Read();
        s.Write();
        s.Relax();

        GoodStudent s1 = new GoodStudent { name = "John" };
        s1.Study();

        LazyStudent s2 = new LazyStudent { name = "Tim" };
        s2.Study();
    }

}