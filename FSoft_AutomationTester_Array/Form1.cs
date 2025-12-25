using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSoft_AutomationTester_Array
{
    public class Form1
    {
        // ===============================
        //  ARRAY OPERATIONS
        // ===============================

        // 1. Traverse Array
        public static void Traverse(int[] A)
        {
            foreach (var v in A)
                Console.Write(v + " ");
        }

        // 2. Find MIN
        public static int FindMin(int[] A)
        {
            int m = A[0];
            for (int i = 1; i < A.Length; i++)
                if (A[i] < m)
                    m = A[i];
            return m;
        }

        // 3. Find MAX
        public static int FindMax(int[] A)
        {
            int m = A[0];
            for (int i = 1; i < A.Length; i++)
                if (A[i] > m)
                    m = A[i];
            return m;
        }

        // 4. Second Largest
        public static int SecondLargest(int[] A)
        {
            int max1 = int.MinValue;
            int max2 = int.MinValue;

            foreach (var v in A)
            {
                if (v > max1)
                {
                    max2 = max1;
                    max1 = v;
                }
                else if (v > max2 && v != max1)
                {
                    max2 = v;
                }
            }
            return max2;
        }

        // 5. K-th Largest
        public static int KthLargest(int[] A, int k)
        {
            int[] top = new int[k];
            for (int i = 0; i < k; i++)
                top[i] = int.MinValue;

            foreach (var v in A)
            {
                for (int i = 0; i < k; i++)
                {
                    if (v > top[i])
                    {
                        for (int j = k - 1; j > i; j--)
                            top[j] = top[j - 1];

                        top[i] = v;
                        break;
                    }
                }
            }

            return top[k - 1];
        }


        // ===============================
        //  SORTING
        // ===============================

        // 6. Bubble Sort
        public static void BubbleSort(int[] A)
        {
            int n = A.Length;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - 1; j++)
                    if (A[j] > A[j + 1])
                    {
                        int temp = A[j];
                        A[j] = A[j + 1];
                        A[j + 1] = temp;
                    }

                Console.WriteLine($"Pass {i + 1}: [{string.Join(", ", A)}]");
            }
        }

        // 7. Selection Sort
        public static void SelectionSort(int[] A)
        {
            int n = A.Length;
            for (int i = 0; i < n; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                    if (A[j] < A[minIdx])
                        minIdx = j;

                int tmp = A[i];
                A[i] = A[minIdx];
                A[minIdx] = tmp;

                Console.WriteLine($"Step {i + 1}: [{string.Join(", ", A)}]");
            }
        }

        // 8. Insertion Sort
        public static void InsertionSort(int[] A)
        {
            for (int i = 1; i < A.Length; i++)
            {
                int key = A[i];
                int j = i - 1;

                while (j >= 0 && A[j] > key)
                {
                    A[j + 1] = A[j];
                    j--;
                }

                A[j + 1] = key;
                Console.WriteLine($"Step {i}: [{string.Join(", ", A)}]");
            }
        }


        // ===============================
        //  SEARCHING
        // ===============================

        // 9. Linear Count
        public static int CountOccurrence(int[] A, int X)
        {
            int count = 0;
            foreach (var v in A)
                if (v == X)
                    count++;
            return count;
        }

        // 10. Binary Search – First Occurrence
        public static int BinaryFirst(int[] A, int X)
        {
            int l = 0, r = A.Length - 1, res = -1;
            while (l <= r)
            {
                int mid = (l + r) / 2;
                if (A[mid] == X)
                {
                    res = mid;
                    r = mid - 1;
                }
                else if (A[mid] < X)
                    l = mid + 1;
                else
                    r = mid - 1;
            }
            return res;
        }

        // 11. Binary Search – Last Occurrence
        public static int BinaryLast(int[] A, int X)
        {
            int l = 0, r = A.Length - 1, res = -1;
            while (l <= r)
            {
                int mid = (l + r) / 2;
                if (A[mid] == X)
                {
                    res = mid;
                    l = mid + 1;
                }
                else if (A[mid] < X)
                    l = mid + 1;
                else
                    r = mid - 1;
            }
            return res;
        }


        // ===============================
        //  LINKED LIST
        // ===============================

        public class Node
        {
            public int Data;
            public Node Next;
            public Node(int d) { Data = d; }
        }

        // 12. Count Nodes
        public static int CountNodes(Node head)
        {
            int c = 0;
            while (head != null)
            {
                c++;
                head = head.Next;
            }
            return c;
        }

        // 13. Max in Linked List
        public static int MaxLinked(Node head)
        {
            int m = head.Data;
            head = head.Next;

            while (head != null)
            {
                if (head.Data > m) m = head.Data;
                head = head.Next;
            }
            return m;
        }

        // 14. Reverse Linked List
        public static Node Reverse(Node head)
        {
            Node prev = null, cur = head;

            while (cur != null)
            {
                Node nxt = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = nxt;
            }
            return prev;
        }

        // 15. Merge Two Sorted Lists
        public static Node MergeLists(Node l1, Node l2)
        {
            Node dummy = new Node(0);
            Node tail = dummy;

            while (l1 != null && l2 != null)
            {
                if (l1.Data < l2.Data)
                {
                    tail.Next = l1;
                    l1 = l1.Next;
                }
                else
                {
                    tail.Next = l2;
                    l2 = l2.Next;
                }
                tail = tail.Next;
            }

            tail.Next = (l1 != null) ? l1 : l2;
            return dummy.Next;
        }

        // 16. Detect Cycle
        public static bool HasCycle(Node head)
        {
            Node slow = head, fast = head;

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;

                if (slow == fast)
                    return true;
            }
            return false;
        }


        // ===============================
        //  STACK & QUEUE
        // ===============================

        // 17. Stack Simulation
        public static List<char> SimulateStack(string seq)
        {
            var stack = new List<char>();
            var output = new List<char>();

            foreach (var ch in seq)
            {
                if (ch != '*')
                {
                    // push
                    stack.Add(ch);
                }
                else
                {
                    // safe pop: only pop when stack has items
                    if (stack.Count > 0)
                    {
                        output.Add(stack[^1]);               // read top
                        stack.RemoveAt(stack.Count - 1);     // pop
                    }
                    // else ignore extra '*'
                }
            }

            return output;
        }


        // 18. Queue Simulation
        public static List<char> SimulateQueue(string seq)
        {
            Queue<char> q = new Queue<char>();
            List<char> output = new List<char>();

            foreach (var ch in seq)
            {
                if (ch != '*')
                    q.Enqueue(ch);
                else
                    output.Add(q.Dequeue());
            }

            return output;
        }


        // ===============================
        //  RECURSION
        // ===============================

        // 19. Factorial
        public static int Fact(int n)
        {
            if (n <= 1) return 1;
            return n * Fact(n - 1);
        }

        // 20. Fibonacci
        public static int Fib(int n)
        {
            if (n <= 1) return n;
            return Fib(n - 1) + Fib(n - 2);
        }

        // 21. Reverse String
        public static string ReverseString(string s)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in s)
                stack.Push(c);

            char[] result = new char[s.Length];
            int i = 0;

            while (stack.Count > 0)
                result[i++] = stack.Pop();

            return new string(result);
        }
    }

}
