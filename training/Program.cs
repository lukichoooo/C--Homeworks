namespace training;

class Program
{
    static void Main(string[] args)
    {

        // 5 most frequenc character

        // int[] A = { 4, 4, 1, 2, 2 };

        // Array.Sort(A);
        // int maxFreq = 1;
        // int currFreq = 1;
        // int maxFreqVal = A[0];

        // for (int i = 1; i < A.Length; i++)
        // {
        //     if (A[i] == A[i - 1])
        //         currFreq++;
        //     else currFreq = 0;

        //     if (maxFreq < currFreq)
        //     {
        //         maxFreqVal = A[i];
        //         maxFreq = currFreq;
        //     }
        // }

        // Console.WriteLine($"most frequent value is: {maxFreqVal}, repeating {maxFreq} times");




        // 4 check anagrams

        string s1 = "abab";
        string s2 = "cc";

        int xorVal = 0;

        int[] freq = new int[256];
        foreach (char c in s1) freq[c]++;
        foreach (char c in s2) freq[c]--;

        Console.WriteLine(freq.All(f => f == 0) == true ? "True" : "False");



        // 3 find third DESC ordered number

        // void swap(ref int a, ref int b)
        // {
        //     a ^= b;
        //     b ^= a;
        //     a ^= b;
        // }

        // const int k = 3;
        // const int targetIdx = k - 1;

        // int[] A = { 2, 2, 3, 1 };

        // int n = A.Length;
        // int orderIdx = -1;

        // int L = 0, R = A.Length - 1;

        // while (orderIdx != targetIdx)
        // {
        //     int pivIdx = Random.Shared.Next(L, R + 1);
        //     int piv = A[pivIdx];

        //     int i = L, j = R;
        //     while (i < j)
        //     {
        //         // DESC
        //         while (i < R && A[i] > piv) i++;
        //         while (j > L && A[j] < piv) j--;
        //         if (i <= j)
        //         {
        //             swap(ref A[i], ref A[j]);
        //             i++;
        //             j--;
        //         }
        //     }
        //     orderIdx = j;

        //     if (orderIdx < targetIdx)
        //         L = orderIdx + 1;
        //     else if (orderIdx > targetIdx)
        //         R = orderIdx - 1;
        // }

        // Console.WriteLine(A[targetIdx]);



    }
}