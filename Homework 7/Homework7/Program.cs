using System;

namespace Homework7
{
    class Program
    {
        static void Main(string[] args)
        {
            // // 1
            // double circleRadius = double.Parse(Console.ReadLine());
            // double squareSide = 2 * circleRadius;
            // double squareArea = Math.Pow(squareSide, 2);
            // double innerSquareSide = Math.Sqrt(2) * circleRadius;
            // Console.WriteLine($"{squareArea - Math.Pow(innerSquareSide, 2):F2}");

            // // 2
            // int n = int.Parse(Console.ReadLine());
            // char winningChar = char.Parse(Console.ReadLine());
            // bool isWinning = true;
            // for (int i = 1; i < n; i++)
            // {
            //     char c = char.Parse(Console.ReadLine());
            //     if (c != winningChar)
            //         isWinning = false;
            // }
            // Console.WriteLine(isWinning ? "Yes!" : "No!");

            // // 3
            // int win = Console.Read() - '0';
            // int loss = Console.Read() - '0';
            // int draw = Console.Read() - '0';
            // Console.WriteLine(win * 3 + draw);

            // // 4
            // const int incomePerHour = 10;
            // const int overTimeIncomePerHour = 5;
            // const int weekendMultiplier = 2;
            // int totalIncome = 0;
            // for (int i = 0; i < 7; ++i)
            // {
            //     int dailyIncome = 0;
            //     int hours = int.Parse(Console.ReadLine());

            //     dailyIncome += hours * incomePerHour;
            //     if (hours > 8)
            //         dailyIncome += (hours - 8) * overTimeIncomePerHour;

            //     if (i <= 5)
            //         totalIncome += dailyIncome;
            //     else
            //         totalIncome += dailyIncome * weekendMultiplier;
            // }
            // Console.WriteLine(totalIncome);


            // // 5
            // int n = int.Parse(Console.ReadLine());
            // int prevDay = 0;
            // int improvementDays = 0;
            // for (int i = 1; i <= n; ++i)
            // {
            //     int currentDay = int.Parse(Console.ReadLine());
            //     if (currentDay > prevDay)
            //         improvementDays++;

            //     prevDay = currentDay;
            // }
            // Console.WriteLine(improvementDays);


            // 6
            int n = int.Parse(Console.ReadLine());
            string[] arr = new string[]{
                "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
                "hello", "hi", "greetings", "hey", "bye", "farewell", "see you", "later", "goodbye", "adios"
            };

            bool found = false;
            foreach (string s in arr)
            {
                if (s.Length == n)
                {
                    Console.WriteLine(s);
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("No element found found");
        }
    }
}