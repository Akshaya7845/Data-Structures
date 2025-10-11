using System;
using System.Collections.Generic;//list and colections we use here
using MyApp.Models; 

namespace MyApp.Algorithms
{
    public static class SortAlgorithms
    {
        public static void MergeSort(List<Customer> list, Comparison<Customer> cmp)
        {
            if (cmp == null) throw new ArgumentNullException(nameof(cmp));
            if (list.Count <= 1) return;
            MergeSortRecursive(list, 0, list.Count - 1, cmp);
        }

        private static void MergeSortRecursive(List<Customer> list, int left, int right, Comparison<Customer> cmp)
        {
            if (left >= right) return; 
            int mid = left + (right - left) / 2;//to det mid array for split the left and right subarray
            MergeSortRecursive(list, left, mid, cmp);//sort left
            MergeSortRecursive(list, mid + 1, right, cmp);//sort right
            Merge(list, left, mid, right, cmp);//merge
        }

        private static void Merge(List<Customer> list, int left, int mid, int right, Comparison<Customer> cmp)//left right  subarray start and end 
        {
            var L = new List<Customer>();//left
            var R = new List<Customer>();//right ---> temporary list to hold subarray

            for (int i = left; i <= mid; i++) L.Add(list[i]);
            for (int j = mid + 1; j <= right; j++) R.Add(list[j]);

            int iIdx = 0, jIdx = 0, k = left; //idx and jdx are index for left and right
            while (iIdx < L.Count && jIdx < R.Count)
            {
                if (cmp(L[iIdx], R[jIdx]) <= 0)
                    list[k++] = L[iIdx++]; //compare left and right and after that merge
                else
                    list[k++] = R[jIdx++];
            }

            while (iIdx < L.Count) list[k++] = L[iIdx++];
            while (jIdx < R.Count) list[k++] = R[jIdx++]; // copy the remaining values from the list that means k
        }

        public static void QuickSort(List<Customer> list, Comparison<Customer> cmp)
        {
            if (cmp == null) throw new ArgumentNullException(nameof(cmp));
            QuickSortRecursive(list, 0, list.Count - 1, cmp);
        }

        private static void QuickSortRecursive(List<Customer> list, int low, int high, Comparison<Customer> cmp)
        { ///pivot value take as per first,last or random
            if (low < high)
            {
                int pi = Partition(list, low, high, cmp);
                QuickSortRecursive(list, low, pi - 1, cmp)//before pivot left side
                QuickSortRecursive(list, pi + 1, high, cmp);//after pivot value right array
            }
        }

        private static int Partition(List<Customer> list, int low, int high, Comparison<Customer> cmp)
        {
            Customer pivot = list[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (cmp(list[j], pivot) <= 0)
                {
                    i++;
                    (list[i], list[j]) = (list[j], list[i]);//swaping is done here
                }
            }
            (list[i + 1], list[high]) = (list[high], list[i + 1]);
            return i + 1; //finally swap pivot element at cuurent position
        }

        public static int BinarySearch(List<Customer> list, Customer key, Comparison<Customer> cmp)
        {
            if (cmp == null) throw new ArgumentNullException(nameof(cmp));

            int lo = 0, hi = list.Count - 1;
            while (lo <= hi)
            {
                int mid = lo + (hi - lo) / 2;
                int result = cmp(list[mid], key);
                if (result == 0)
                    return mid;
                else if (result < 0)
                    lo = mid + 1;
                else
                    hi = mid - 1;
            }
            return -1;
        }
    }
}
