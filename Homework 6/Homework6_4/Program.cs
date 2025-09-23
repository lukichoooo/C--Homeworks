Console.WriteLine("Enter n: ");
int size = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter n: ");
int n = Convert.ToInt32(Console.ReadLine());
int[] array = new int[size];
for (int i = 0; i < size; i++)
{
    Console.WriteLine("Enter array element: ");
    array[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine(array.select().orderby(x => x).limit(n).tostring());