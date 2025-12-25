using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FSoft_AutomationTester_Array.Form2;

namespace FSoft_AutomationTester_Array
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //FORM 1
            //********************************
            // ===============================
            // LINKED LIST TEST
            // ===============================

                // Merge Sorted Lists
                    //Form1.Node l1 = new Form1.Node(1);
                    //l1.Next = new Form1.Node(3);
                    //l1.Next.Next = new Form1.Node(5);

                    //Form1.Node l2 = new Form1.Node(2);
                    //l2.Next = new Form1.Node(4);
                    //l2.Next.Next = new Form1.Node(6);

                    //Console.WriteLine("Merged List:");
                    //Form1.Node merged = Form1.MergeLists(l1, l2);
                    //while (merged != null)
                    //{
                    //    Console.Write(merged.Data + " ");
                    //    merged = merged.Next;
                    //}

                // Cycle detection
                    //Form1.Node cycle = new Form1.Node(1);
                    //cycle.Next = new Form1.Node(2);
                    //cycle.Next.Next = cycle; // tạo cycle
                    //Console.WriteLine("Has Cycle = " + Form1.HasCycle(cycle)); // true

            // ===============================
            // RECURSION TEST
            // ===============================
                    
                    //Console.WriteLine("Enter m for Fact(m): ");
                    //int m = int.Parse(Console.ReadLine() ?? "0");
                    //Console.WriteLine($"Factorial of {m} is : " + Form1.Fact(m));

                    //Console.WriteLine("Enter n for Fib(n): ");
                    //int n = int.Parse(Console.ReadLine() ?? "0");
                    //Console.WriteLine($"Fib({n}) = " + Form1.Fib(n));
                    //Console.Write($"Fibonacci series of {n} numbers is : ");
                    //for (int i = 0; i < n; i++) 
                    //{
                    //    Console.Write(Form1.Fib(i) + " ");
                    //}

                    //Console.Write("Input the string: ");
                    //string n = Console.ReadLine() ?? "";
                    //Console.WriteLine("Reverse = " + Form1.ReverseString(n));




//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
            //FORM 2
            //********************************
            // ==================================================
            // TEMPLATE 1 — Count Occurrence
            // ==================================================

                    //Console.Write("Input the size of the array: ");
                    //int n = int.Parse(Console.ReadLine() ?? "0");
                    //int[] arr = new int[n];
                    //Console.WriteLine("Enter array elements:");
                    //for (int i = 0; i < n; i++)
                    //{
                    //    Console.Write($"Element {i}: ");
                    //    arr[i] = int.Parse(Console.ReadLine() ?? "0");
                    //}

                    //Console.WriteLine("Input number needed to be excercute: ");
                    //int x = int.Parse(Console.ReadLine() ?? "0");

                    //Form1.Traverse(arr); //Duyệt mảng

                    //Console.WriteLine($"Count {x} = " + Form2.CountOccurrence(arr, x));

            // ==================================================
            // TEMPLATE 2 — Find Min / Max
            // ==================================================

                    //Console.WriteLine("Min = " + Form2.FindMin(arr));
                    //Console.WriteLine("Max = " + Form2.FindMax(arr));

            // ==================================================
            // TEMPLATE 3 — Bubble Sort
            // ==================================================

                    //Console.WriteLine("\nBubble Sort:");
                    //Form2.BubbleSort(arr);

            // ==================================================
            // TEMPLATE 4 — Selection Sort
            // ==================================================

                    //Console.WriteLine("\nSelection Sort:");
                    //Form2.SelectionSort(arr);

            // ==================================================
            // TEMPLATE 5 — Binary
            // ==================================================
                    
                    //Console.WriteLine($"Binary Search {x} = " + Form3.BinarySearch(arr, x));
                    //Console.WriteLine($"\nBinary First of {x} = " + Form2.BinaryFirst(arr, x));
                    //Console.WriteLine($"\nBinary Last of {x} = " + Form1.BinaryLast(arr, x));

            // ==================================================
            // TEMPLATE 6 — Reverse Linked List
            // ==================================================

                    //Console.WriteLine("\nCreate Linked List:");
                    //int n = int.Parse(Console.ReadLine() ?? "0");
                    //Form2.Node head = Form2.CreateList(n);
            

                    //Console.WriteLine("\nReverse Linked List:");
                    //Form2.Node rev = Form2.ReverseList(head);
                    //while (rev != null)
                    //{
                    //    Console.Write(rev.Data + " ");
                    //    rev = rev.Next;
                    //}

            // ==================================================
            // TEMPLATE 7 — Count Nodes
            // ==================================================

                    //Console.WriteLine("\n\nNode Count = " + Form2.CountNodes(head));

            // ==================================================
            // TEMPLATE 8 — Max in Linked List
            // ==================================================

                    //Console.WriteLine("Max Linked = " + Form2.MaxLinked(head));

            // ==================================================
            // TEMPLATE 8.1 — Sum 2 Linked List (add two numbers represented by linked lists. The digits are stored in reverse order, and each of their nodes contains a single digit)
            // ==================================================

                    //int[] A = { };
                    //int[] B = { };

                    //// ✅ Chuyển mảng → Linked List
                    //var l1 = Form2.BuildList(A);
                    //var l2 = Form2.BuildList(B);

                    //// ✅ Gọi hàm cộng
                    //var result = Form2.AddTwoNumbers(l1, l2);

                    //// ✅ In kết quả
                    //Form2.PrintList(result);

            // ============================================================
            // TEMPLATE 8.2 — Intersection of two linked lists: find the intersection point of two linked lists. The lists may have different lengths
            // ============================================================

                    //ListNode a = BuildList(new int[] {1,2,3});
                    //ListNode b = BuildList(new int[] {1,2,3,4,5,6});
                    //PrintList(GetIntersectionByValue(a, b));

            // ============================================================
            // TEMPLATE 8.3 — Partition Linked List: partition a linked list around a given value, such that all nodes less than the value come before all nodes greater than or equal to the value.
            // ============================================================

                    //ListNode head = BuildList(new int[] { 8, 2, 7, 1, 5 });
                    //int x = 5;

                    //ListNode result = Partition(head, x);
                    //PrintList(result);

            // ============================================================
            // TEMPLATE 8.4 — Sort a linked list : using the merge sort algorithm
            // ============================================================

                    //int[] arr = { 4, 2, 1, 3, 5 };
                    //ListNode head = BuildList(arr);

                    //Console.Write("Original: ");
                    //PrintList(head);

                    //head = MergeSort(head);

                    //Console.Write("Sorted: ");
                    //PrintList(head);
    
            // ==================================================
            // TEMPLATE 9 — Stack Simulation
            // ==================================================

                    //Console.WriteLine("\nStack Simulation:");
                    //var stackOut = Form2.SimulateStack("EASY**Q*");
                    //Console.WriteLine(string.Join("", stackOut));
                    //// Expected: SYQ

            // ==================================================
            // TEMPLATE 10 — Queue Simulation
            // ==================================================

                    //Console.WriteLine("Queue Simulation:");
                    //var queueOut = Form2.SimulateQueue("EASY**Q*");
                    //Console.WriteLine(string.Join("", queueOut));
                    //// Expected: EA S

            // ==================================================
            // ADD — Two Digit Numbers
            // ==================================================

                    //Console.WriteLine("\nAdd Two Digit Numbers:");
                    //Console.WriteLine("Input digits of first number (X1 X0): ");
                    //Console.WriteLine("Input X1: ");
                    //int a = int.Parse(Console.ReadLine());  
                    //Console.WriteLine("Input X0: ");
                    //int b = int.Parse(Console.ReadLine());
                    //Console.WriteLine("Input digits of second number (Y1 Y0): ");
                    //Console.WriteLine("Input Y1: ");
                    //int c = int.Parse(Console.ReadLine());
                    //Console.WriteLine("Input Y0: ");
                    //int d = int.Parse(Console.ReadLine());
                    //var result = Form2.AddTwoDigitNumbers(a, b, c, d);
                    //Console.WriteLine($"{result.Z2} {result.Z1} {result.Z0}");




//--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
            //FORM 3
            //********************************
            // ==================================================
            // 2. SECOND / THIRD / K-th LARGEST
            // ==================================================

                    //Console.WriteLine("\nSecond Largest = " + Form3.SecondLargest(A)); // 5
                    //Console.WriteLine("Third Largest = " + Form3.ThirdLargest(A));   // 4
                    //Console.WriteLine("K=2 Largest = " + Form3.KthLargest(A, 2));     // 5

            // ==================================================
            // 3. SECOND / K-th SMALLEST
            // ==================================================

                    //Console.WriteLine("\nSecond Smallest = " + Form3.SecondSmallest(A)); // 2
                    //Console.WriteLine("K=3 Smallest = " + Form3.KthSmallest(A, 3));      // 2

            // ==================================================
            // 6. STACK DATA STRUCTURE
            // ==================================================

                    //Stack<int> stack = new Stack<int>();
                    //int choice;
                    //do
                    //{
                    //    Console.WriteLine("=======================================================");
                    //    Console.WriteLine("                 Stack Operations Menu");
                    //    Console.WriteLine("=======================================================");
                    //    Console.WriteLine("1. Insert items (Push)");
                    //    Console.WriteLine("2. Delete items (Pop)");
                    //    Console.WriteLine("3. Show the number of items");
                    //    Console.WriteLine("4. Show min and max items");
                    //    Console.WriteLine("5. Find an item");
                    //    Console.WriteLine("6. Print all items");
                    //    Console.WriteLine("7. Exit");
                    //    Console.Write("Enter your choice: ");
                    //    choice = int.Parse(Console.ReadLine() ?? "0");
                    //    switch (choice)
                    //    {
                    //        case 1: Console.Write("Enter number to push: ");
                    //                int numToPush = int.Parse(Console.ReadLine() ?? "0");
                    //                stack.Push(numToPush);
                    //                Console.WriteLine($"{numToPush} pushed onto stack.");
                    //                Console.WriteLine();
                    //                break;
                    //        case 2: if (stack.Count > 0)
                    //                {
                    //                    int poppedItem = stack.Pop();
                    //                    Console.WriteLine($"{poppedItem} popped from stack.");
                    //                } else
                    //                {
                    //                    Console.WriteLine("Stack is empty. Cannot pop.");
                    //                }
                    //                Console.WriteLine();
                    //                break;
                    //        case 3: Console.WriteLine($"Number of items in stack: {stack.Count}");
                    //                Console.WriteLine();
                    //                break;
                    //        case 4: if (stack.Count > 0)
                    //                {
                    //                    Console.WriteLine($"Min item: {stack.Min()}");
                    //                    Console.WriteLine($"Max item: {stack.Max()}");
                    //                } else
                    //                {
                    //                    Console.WriteLine("Stack is empty.");
                    //                }
                    //                Console.WriteLine();
                    //                break;
                    //        case 5: Console.Write("Enter item to find: ");
                    //                int itemToFind = int.Parse(Console.ReadLine() ?? "0");
                    //                if (stack.Contains(itemToFind))
                    //                {
                    //                    Console.WriteLine($"{itemToFind} is in the stack.");
                    //                } else
                    //                {
                    //                    Console.WriteLine($"{itemToFind} is not in the stack.");
                    //                }
                    //                Console.WriteLine();
                    //                break;
                    //        case 6: foreach (int item in stack)
                    //                {
                    //                    Console.Write(item + " ");
                    //                }
                    //                Console.WriteLine();
                    //                break;
                    //        case 7: Console.WriteLine("Exiting...");
                    //                Console.WriteLine();
                    //                break;
                    //        default: Console.WriteLine("Invalid choice. Please try again.");
                    //                 Console.WriteLine();
                    //                 break;
                    //    }
                    //} while (choice != 7);
        }

    }
}
