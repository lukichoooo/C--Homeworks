using System;

namespace Training
{
    class DST
    {
        private class Node
        {
            public int val = 0,
                lazy = 0;
            public int L = 0,
                R = 0;
            public Node left = null,
                right = null;

            public Node(int l, int r)
            {
                L = l;
                R = r;
            }
        }

        private Node root;
        readonly int N;

        public DST(int n)
        {
            N = n;
            root = new Node(0, N - 1);
        }

        private void push(Node u, int L, int R)
        {
            if (u == null || u.lazy == 0)
                return;
            int mid = (u.L + u.R) / 2;
            if (u.left == null)
                u.left = new Node(u.L, mid);
            if (u.right == null)
                u.right = new Node(mid + 1, u.R);

            u.left.val += u.lazy * (mid - u.L + 1);
            u.right.val += u.lazy * (u.R - mid);

            u.left.lazy += u.lazy;
            u.right.lazy += u.lazy;
            u.lazy = 0;
        }

        public void update(int L, int R, int val) => update(ref root, root.L, root.R, L, R, val);

        public int sum(int L, int R) => sum(ref root, root.L, root.R, L, R);

        private void update(ref Node u, int L, int R, int qL, int qR, int val)
        {
            if (L > qR || R < qL)
                return;
            if (u == null)
                u = new Node(L, R);
            if (L >= qL && qR >= R)
            {
                u.lazy += val;
                u.val += val * (R - L + 1);
                return;
            }

            push(u, L, R);
            int mid = (L + R) / 2;

            update(ref u.left, L, mid, qL, qR, val);
            update(ref u.right, mid + 1, R, qL, qR, val);

            u.val = (u.left?.val ?? 0) + (u.right?.val ?? 0);
        }

        private int sum(ref Node u, int L, int R, int qL, int qR)
        {
            if (u == null || L > qR || R < qL)
                return 0;

            push(u, L, R);

            if (L >= qL && R <= qR)
                return u.val;

            int mid = (L + R) / 2;
            return sum(ref u.left, L, mid, qL, qR) + sum(ref u.right, mid + 1, R, qL, qR);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DST st = new DST(10);
            st.update(0, 0, 10);
            st.update(1, 1, 10);
            st.update(2, 2, 10);
            st.update(3, 3, 10);
            st.update(4, 4, 10);
            st.update(5, 5, 10);
            st.update(6, 6, 10);
            st.update(7, 7, 10);
            st.update(8, 8, 10);
            st.update(9, 9, 10);

            Console.WriteLine(st.sum(0, 9));
        }
    }
}
