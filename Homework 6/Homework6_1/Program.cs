//1

Console.WriteLine("Write Array Size!");
int size = Convert.ToInt32(Console.ReadLine());
int[] array = new int[size];
for (int i = 0; i < size; i++)
{
    Console.WriteLine("Write Array Element!");
    array[i] = Convert.ToInt32(Console.ReadLine());
}
int[] evens = new int[size];
int[] odds = new int[size];
int oddCount = 0;
int evenCount = 0;
array.ToList().ForEach(x =>
{
    if (x % 2 != 0)
    {
        odds[oddCount++] = x;
    }
    else
    {
        evens[evenCount++] = x;
    }
});

Console.WriteLine("Odd Array!");
for (int i = 0; i < oddCount; i++)
{
    Console.WriteLine(odds[i]);
}
Console.WriteLine("Even Array!");
for (int i = 0; i < evenCount; i++)
{
    Console.WriteLine(evens[i]);
}

