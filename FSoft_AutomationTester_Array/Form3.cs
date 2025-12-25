using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace FSoft_AutomationTester_Array
{
    public class Form3
    {
        // ================================
        // 1. MIN / MAX
        // ================================
        public static int FindMin(int[] a)
        {
            int min = a[0];
            foreach (int v in a)
            {
                if (v < min) min = v;
            }
            return min;
        }

        public static int FindMax(int[] a)
        {
            int max = a[0];
            foreach (int v in a)
            {
                if (v > max) max = v;
            }
            return max;
        }

        // ================================
        // 2. SECOND / K-th LARGEST
        // ================================
        public static int SecondLargest(int[] a)
        {
            int max1 = int.MinValue;
            int max2 = int.MinValue;

            foreach (int v in a)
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

        public static int ThirdLargest(int[] a)
        {
            int max1 = int.MinValue;
            int max2 = int.MinValue;
            int max3 = int.MinValue;

            foreach (int v in a)
            {
                if (v > max1)
                {
                    max3 = max2;
                    max2 = max1;
                    max1 = v;
                }
                else if (v > max2 && v != max1)
                {
                    max3 = max2;
                    max2 = v;
                }
                else if (v > max3 && v != max2 && v != max1)
                {
                    max3 = v;
                }
            }
            return max3;
        }

        public static int KthLargest(int[] a, int k)
        {
            Array.Sort(a);
            return a[a.Length - k];
        }

        // ================================
        // 3. SECOND / K-th SMALLEST
        // ================================
        public static int SecondSmallest(int[] a)
        {
            int min1 = int.MaxValue;
            int min2 = int.MaxValue;

            foreach (int v in a)
            {
                if (v < min1)
                {
                    min2 = min1;
                    min1 = v;
                }
                else if (v < min2 && v != min1)
                {
                    min2 = v;
                }
            }
            return min2;
        }

        public static int KthSmallest(int[] a, int k)
        {
            Array.Sort(a);
            return a[k - 1];
        }

        // ================================
        // 4. SORTING
        // ================================
        public static void BubbleSort(int[] a)
        {
            int n = a.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (a[j] > a[j + 1])
                    {
                        int tmp = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = tmp;
                    }
                }
            }
        }

        public static void SelectionSort(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[j] < a[minIdx]) minIdx = j;
                }
                int tmp = a[i];
                a[i] = a[minIdx];
                a[minIdx] = tmp;
            }
        }

        public static void InsertionSort(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int j = i - 1;
                while (j >= 0 && a[j] > key)
                {
                    a[j + 1] = a[j];
                    j--;
                }
                a[j + 1] = key;
            }
        }

        // ================================
        // 5. SEARCHING
        // ================================
        public static int CountOccurrences(int[] a, int x)
        {
            int count = 0;
            foreach (int v in a)
            {
                if (v == x) count++;
            }
            return count;
        }

        public static int BinarySearch(int[] a, int x)
        {
            int l = 0, r = a.Length - 1;
            while (l <= r)
            {
                int mid = (l + r) / 2;
                if (a[mid] == x) return mid;
                if (a[mid] < x) l = mid + 1;
                else r = mid - 1;
            }
            return -1;
        }

        public static int BinaryFirst(int[] a, int x)
        {
            int l = 0, r = a.Length - 1, ans = -1;
            while (l <= r)
            {
                int mid = (l + r) / 2;
                if (a[mid] == x)
                {
                    ans = mid;
                    r = mid - 1;
                }
                else if (a[mid] < x)
                {
                    l = mid + 1;
                }
                else
                {
                    r = mid - 1;
                }
            }
            return ans;
        }

        public static int BinaryLast(int[] a, int x)
        {
            int l = 0, r = a.Length - 1, ans = -1;
            while (l <= r)
            {
                int mid = (l + r) / 2;
                if (a[mid] == x)
                {
                    ans = mid;
                    l = mid + 1;
                }
                else if (a[mid] < x)
                {
                    l = mid + 1;
                }
                else
                {
                    r = mid - 1;
                }
            }
            return ans;
        }
    }
}
