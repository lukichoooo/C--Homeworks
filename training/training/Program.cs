namespace training;

class Program
{
    static void Main(string[] args)
    {
        const string relateivePath = "test.txt";
        int numberOfLines = int.Parse(Console.ReadLine());
        for (int i = 0; i < numberOfLines; i++)
        {
            File.AppendAllText(relateivePath, "\n" + Console.ReadLine());
        }
    }
}