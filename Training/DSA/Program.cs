
public class SegmentTree
{
    private int[] _ST;
    private int _n;

    private int Parent(int idx) => idx / 2;
    private int Left(int idx) => idx * 2;
    private int Right(int idx) => (idx * 2) + 1;

    public SegmentTree(int[] A)
    {
        _n = A.Length;
        _ST = new int[2 * _n];
        for (int i = 0; i < _n; ++i)
        {
            int idx = i + _n;
            _ST[idx] = A[i];
        }
        for (int idx = _n - 1; idx > 0; --idx)
            _ST[idx] = _ST[Left(idx)] + _ST[Right(idx)];
    }

    public int GetRangeSum(int L, int R)
    {
        L += _n;
        R += _n;
        int sum = 0;
        while (L <= R)
        {
            if (L % 2 == 0)
                sum += _ST[L++];
            if (R % 2 == 1)
                sum += _ST[R--];
            R = Parent(R);
            L = Parent(L);
        }
        return sum;
    }
}


public class Program
{
    public static void Main()
    {
        SegmentTree seg = new([1, 2, 3, 4, 5]);
        Console.WriteLine(seg.GetRangeSum(1, 3));
    }
}
