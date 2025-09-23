//3
Console.WriteLine("Enter an array size:");
int size = Convert.ToInt32(Console.ReadLine());
int[] array = new int[size];
Conosle.WriteLine("Enter array elements:");
for (int i = 0; i < size; i++)
{
    array[i] = Convert.ToInt32(Console.ReadLine());
}
Dictionary<int, int> > countUniqueNums = new Dictionary<int, int>();
foreach (int num in array)
{
    if (countUniqueNums.ContainsKey(num))
    {
        countUniqueNums[num]++;
    }
    else
    {
        countUniqueNums[num] = 1;
    }
}

Console.WriteLine("Unique numbers and their counts:");
foreach (var pair in countUniqueNums)
{
    Console.WriteLine($"{pair.Key} appears {pair.Value} times");
}
