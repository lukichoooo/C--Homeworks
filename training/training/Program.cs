namespace training;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Please input your name, surname and age:");
        
        string name = Console.ReadLine();
        string surname = Console.ReadLine();
        sbyte age = SByte.Parse(Console.ReadLine());
        
        Console.WriteLine($"Hello {name} {surname}, {age}!");
    }
}