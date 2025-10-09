using System;
namespace TitanicDataArray.Controller
{
    public static class SearchManager
    {
//linear search
        public static int LinearSearch1D(string[] names, string target)
        {
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i].Equals(target, StringComparison.OrdinalIgnoreCase))// ordinal compares Character by character ignorecase for eg jack ,Jack,jaCk all are same
                    return i;
            }
            return -1;
        }
        public static int LinearSearch2D(object[,] array, string target)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                if (array[i, 1].ToString().Equals(target, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
        public static int LinearSearchJagged(object[][] array, string target)
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i][1].ToString().Equals(target, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
//binary search
        public static int BinarySearch1D(string[] names, string target)
        {
            Array.Sort(names); // sorts in place
            int left = 0, right = names.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int cmp = string.Compare(names[mid], target, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }
        public static int BinarySearch2D(object[,] array, string target)
        {
            int rows = array.GetLength(0);
            string[] names = new string[rows];
            for (int i = 0; i < rows; i++)
                names[i] = array[i, 1].ToString();
            Array.Sort(names); //sort before binary search

            int left = 0, right = names.Length - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;
                int cmp = string.Compare(names[mid], target, StringComparison.OrdinalIgnoreCase);

                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }
        public static int BinarySearchJagged(object[][] array, string target)
        {
            string[] names = new string[array.Length];
            for (int i = 0; i < array.Length; i++)
                names[i] = array[i][1].ToString();
            Array.Sort(names);
            int left = 0, right = names.Length - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                int cmp = string.Compare(names[mid], target, StringComparison.OrdinalIgnoreCase);

                if (cmp == 0) return mid;
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }
    }
}
