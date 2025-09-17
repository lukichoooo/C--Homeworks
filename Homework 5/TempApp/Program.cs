using System;

// 1
Console.WriteLine("input a num");
int num = int.Parse(Console.ReadLine());
Console.WriteLine(num % 5 == 0 ? "Yes" : "No");

// 2
Console.WriteLine("input two nums");
int maxNum = int.Parse(Console.ReadLine());
int minNum = int.Parse(Console.ReadLine());

if (maxNum < minNum) (maxNum, minNum) = (minNum, maxNum);

if (minNum == 0) throw new Exception("minNum can't be 0");

Console.WriteLine(
    $"sum: {minNum + maxNum} \nsub: {maxNum - minNum} \nprod: {maxNum * minNum} \ndiv: {maxNum / minNum}"
);

// 3
Console.WriteLine("input two nums");
Console.Write("\nX= ");
int x = int.Parse(Console.ReadLine());
Console.Write("\nY= ");
int y = int.Parse(Console.ReadLine());

x ^= y;
y ^= x;
x ^= y;

Console.WriteLine($"X= {x}, Y= {y}");

// 4
Console.WriteLine("input a num");
int a = int.Parse(Console.ReadLine());
for (int i = 1; i < 10; ++i)
{
    Console.WriteLine($"{a} x {i} = {i * a}");
}

// 6
Console.WriteLine("input a num");
int n = int.Parse(Console.ReadLine());
for (int i = 2; i < n; i += 2)
{
    Console.WriteLine($"{i * i}");
}
