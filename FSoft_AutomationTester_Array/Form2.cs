using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FSoft_AutomationTester_Array
{
    public class Form2
    {
        // ============================================================
        // TEMPLATE 1 — Đếm số lần xuất hiện (Linear Count)
        // ============================================================
        public static int CountOccurrence(int[] A, int X)
        {
            int count = 0;
            foreach (int v in A)
            {
                if (v == X)
                    count++;
            }
            return count;
        }

        // ============================================================
        // TEMPLATE 2 — Tìm Min/Max
        // ============================================================
        public static int FindMin(int[] A)
        {
            int m = A[0];
            for (int i = 1; i < A.Length; i++)
            {
                if (A[i] < m)
                    m = A[i];
            }
            return m;
        }
        public static int FindMax(int[] A)
        {
            int m = A[0];
            for (int i = 1; i < A.Length; i++)
            {
                if (A[i] > m)
                    m = A[i];
            }
            return m;
        }

        // ============================================================
        // TEMPLATE 3 — Bubble Sort (In từng bước)
        // ============================================================
        public static void BubbleSort(int[] A)
        {
            int n = A.Length;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n - 1; j++)
                {
                    if (A[j] > A[j + 1])
                    {
                        int temp = A[j];
                        A[j] = A[j + 1];
                        A[j + 1] = temp;
                    }
                }
                Console.WriteLine($"Pass {i + 1}: [{string.Join(", ", A)}]");
            }
        }

        // ============================================================
        // TEMPLATE 4 — Selection Sort
        // ============================================================
        public static void SelectionSort(int[] A)
        {
            int n = A.Length;
            for (int i = 0; i < n; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (A[j] < A[minIdx])
                        minIdx = j;
                }

                int temp = A[i];
                A[i] = A[minIdx];
                A[minIdx] = temp;

                Console.WriteLine($"Step {i + 1}: [{string.Join(", ", A)}]");
            }
        }

        // ============================================================
        // TEMPLATE 5 — Binary Search (First Occurrence)
        // ============================================================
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
                {
                    l = mid + 1;
                }
                else
                {
                    r = mid - 1;
                }
            }

            return res;
        }

        // ============================================================
        // TEMPLATE 6 — Reverse Linked List
        // ============================================================
        public class Node
        {
            public int Data;
            public Node Next;
            public Node(int data) { Data = data; }
        }
        public static Node InsertLast(Node head, int value)
        {
            Node newNode = new Node(value);

            if (head == null)
                return newNode;

            Node cur = head;
            while (cur.Next != null)
            {
                cur = cur.Next;
            }

            cur.Next = newNode;
            return head;
        }
        public static Node CreateList(int n)
        {
            Node head = null;

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter value {i + 1}: ");
                int value = int.Parse(Console.ReadLine() ?? "0");

                head = InsertLast(head, value);
            }

            return head;
        }

        public static Node ReverseList(Node head)
        {
            Node prev = null;
            Node cur = head;

            while (cur != null)
            {
                Node nxt = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = nxt;
            }
            return prev;
        }

        // ============================================================
        // TEMPLATE 7 — Count Nodes in Linked List
        // ============================================================
        public static int CountNodes(Node head)
        {
            int count = 0;
            while (head != null)
            {
                count++;
                head = head.Next;
            }
            return count;
        }

        // ============================================================
        // TEMPLATE 8 — Max value in Linked List
        // ============================================================
        public static int MaxLinked(Node head)
        {
            int m = head.Data;
            head = head.Next;

            while (head != null)
            {
                if (head.Data > m)
                    m = head.Data;

                head = head.Next;
            }
            return m;
        }

        // ============================================================
        // TEMPLATE 8.1 — Sum 2 Linked List (add two numbers represented by linked lists. The digits are stored in reverse order, and each of their nodes contains a single digit)
        // ============================================================
        public class ListNode
        {
            public int val;
            public ListNode next;

            public ListNode(int val = 0, ListNode next = null)
            {
                this.val = val;
                this.next = next;
            }
        }
        
        public static ListNode AddTwoNumbers(ListNode l1, ListNode l2)
        {
            ListNode dummy = new ListNode(0);
            ListNode tail = dummy;
            int carry = 0;

            while (l1 != null || l2 != null || carry != 0)
            {
                int x = (l1 != null) ? l1.val : 0;
                int y = (l2 != null) ? l2.val : 0;

                int sum = x + y + carry;
                carry = sum / 10;

                tail.next = new ListNode(sum % 10);
                tail = tail.next;

                if (l1 != null) l1 = l1.next;
                if (l2 != null) l2 = l2.next;
            }

            return dummy.next;
        }

        //Chuyển mảng → Linked List
        // ===== BUILD LIST FROM ARRAY =====
        public static ListNode BuildList(int[] arr)
        {
            if (arr == null || arr.Length == 0)
                return null;

            ListNode head = new ListNode(arr[0]);
            ListNode current = head;

            for (int i = 1; i < arr.Length; i++)
            {
                current.next = new ListNode(arr[i]);
                current = current.next;
            }

            return head;
        }

        // ===== PRINT LIST =====
        public static void PrintList(ListNode head)
        {
            if (head == null)
            {
                Console.WriteLine("null");
                return;
            }
            Console.Write("[");
            while (head != null)
            {
                Console.Write(head.val);
                if (head.next != null)
                    Console.Write(", ");
                head = head.next;
            }
            Console.WriteLine("]");
        }

        // ============================================================
        // TEMPLATE 8.2 — Intersection of two linked lists: find the intersection point of two linked lists. The lists may have different lengths
        // ============================================================
        //Thêm class ListNode ở trên vào đây
        public static ListNode GetIntersectionByValue(ListNode headA, ListNode headB)
        {
            ListNode dummy = new ListNode(0);
            ListNode tail = dummy;

            while (headA != null && headB != null)
            {
                if (headA.val != headB.val)
                    break;

                tail.next = new ListNode(headA.val);
                tail = tail.next;

                headA = headA.next;
                headB = headB.next;
            }

            return dummy.next;
        } // chèn thêm hàm BuildList và PrintList ở trên vào dưới đây

        // ============================================================
        // TEMPLATE 8.3 — Partition Linked List: partition a linked list around a given value, such that all nodes less than the value come before all nodes greater than or equal to the value.
        // ============================================================
        //Thêm class ListNode ở trên vào đây
        public static ListNode Partition(ListNode head, int x)
        {
            // Dummy heads
            ListNode beforeDummy = new ListNode(0);
            ListNode afterDummy = new ListNode(0);

            ListNode before = beforeDummy;
            ListNode after = afterDummy;

            while (head != null)
            {
                if (head.val < x)
                {
                    before.next = head;
                    before = before.next;
                }
                else
                {
                    after.next = head;
                    after = after.next;
                }

                head = head.next;
            }

            // Quan trọng: cắt đuôi list after
            after.next = null;

            // Nối before với after
            before.next = afterDummy.next;

            return beforeDummy.next;
        } // chèn thêm hàm BuildList và PrintList ở trên vào dưới đây

        // ============================================================
        // TEMPLATE 8.4 — Sort a linked list : using the merge sort algorithm
        // ============================================================
        //Thêm class ListNode ở trên vào đây
        public static ListNode MergeSort(ListNode head)
        {
            // Base case
            if (head == null || head.next == null)
                return head;

            // Step 1: split list
            ListNode mid = GetMiddle(head);
            ListNode rightHead = mid.next;
            mid.next = null;

            // Step 2: sort halves
            ListNode left = MergeSort(head);
            ListNode right = MergeSort(rightHead);

            // Step 3: merge
            return Merge(left, right);
        }
        private static ListNode GetMiddle(ListNode head)
        {
            ListNode slow = head;
            ListNode fast = head.next;

            while (fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }

            return slow;
        }
        private static ListNode Merge(ListNode l1, ListNode l2)
        {
            ListNode dummy = new ListNode(0);
            ListNode tail = dummy;

            while (l1 != null && l2 != null)
            {
                if (l1.val <= l2.val)
                {
                    tail.next = l1;
                    l1 = l1.next;
                }
                else
                {
                    tail.next = l2;
                    l2 = l2.next;
                }
                tail = tail.next;
            }

            tail.next = (l1 != null) ? l1 : l2;
            return dummy.next;
        }// chèn thêm hàm BuildList và PrintList ở trên vào dưới đây

        // ============================================================
        // TEMPLATE 9 — Stack Simulation: var seq = SimulateStack("EASY**Q*"); Console.WriteLine(string.Join("", seq));
        // ============================================================
        public static List<char> SimulateStack(string seq)
        {
            Stack<char> stack = new Stack<char>();
            List<char> output = new List<char>();

            foreach (char c in seq)
            {
                if (c != '*')
                    stack.Push(c);
                else
                    output.Add(stack.Pop());
            }

            return output;
        }

        // ============================================================
        // TEMPLATE 10 — Queue Simulation: var seq = SimulateQueue("EASY**Q*"); Console.WriteLine(string.Join("", seq));
        // ============================================================
        public static List<char> SimulateQueue(string seq)
        {
            Queue<char> q = new Queue<char>();
            List<char> output = new List<char>();

            foreach (char c in seq)
            {
                if (c != '*')
                    q.Enqueue(c);
                else
                    output.Add(q.Dequeue());
            }

            return output;
        }

        // ============================================================
        // ADD – TWO DIGIT NUMBER BASE 10
        // ============================================================
        public static (int Z2, int Z1, int Z0) AddTwoDigitNumbers(int X1, int X0, int Y1, int Y0)
        {
            int T0 = X0 + Y0;
            int Z0 = T0 % 10;
            int carry = T0 / 10;

            int T1 = X1 + Y1 + carry;
            int Z1 = T1 % 10;
            int Z2 = T1 / 10;

            return (Z2, Z1, Z0);
        }
    }

}
