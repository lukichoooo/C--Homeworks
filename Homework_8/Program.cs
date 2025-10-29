
// 1
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;

void fun(int a, int b, int n)
{
    for (int i = a; i <= b; ++i)
    {
        int x = (int)Math.Pow(i, n);
        if (x >= a && x <= b)
        {
            Console.WriteLine(x);
        }
        else if (x > b) break;
    }
}

fun(49, 71, 2);
fun(2, 27, 4);


// 2
int countPairs(string s)
{
    HashSet<char> set = new HashSet<char>();
    int count = 0;
    for (int i = 0; i < s.Length; ++i)
    {
        if (set.Contains(s[i])) count++;
        else set.Add(s[i]);
    }
    return count;
}

Console.WriteLine(countPairs("abca"));


// 3
string getCommonEnds(string s1, string s2)
{
    int i = s1.Length - 1;
    int j = s2.Length - 1;
    while (i >= 0 && j >= 0 && s1[i] == s2[j]) { --i; --j; }
    return s1.Substring(i + 1);
}

Console.WriteLine(getCommonEnds("multiplication", "substraction"));


// 4
void funnyListPrint<T>(List<T> ls)
{
    if (typeof(T) == typeof(bool))
    {
        Console.WriteLine($"{ls[0]} {ls[ls.Count - 1]}");
    }
    else if (typeof(T) == typeof(string))
    {
        ls.Cast<string>().Select(w => w.ToUpper()).ToList().ForEach(Console.WriteLine);
    }
    else
    {
        var total = ls.Select(x => Convert.ToDouble(x)).Sum();
        Console.WriteLine(total);
    }
}

// 5
void printAllDigits(int n)
{
    while (n > 0)
    {
        Console.WriteLine(n % 10);
        n /= 10;
    }
}

printAllDigits(123);


// 6
bool containsDuplicates(int[] arr)
{
    HashSet<int> set = new HashSet<int>();
    for (int i = 0; i < arr.Length; ++i)
    {
        if (set.Contains(arr[i])) return true;
        else set.Add(arr[i]);
    }
    return false;
}

containsDuplicates(new int[] { 1, 2, 3, 4, 5 });