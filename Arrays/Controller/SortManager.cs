using System;
using System.Linq;

namespace TitanicDataArray.Controller
{
    public static class SortManager
    {
        // 1d sort by age
        public static void SortByAge1D(double[] ages, string[] names)
        {
            Array.Sort(ages, names);
        }
        // 2d sort by column index eg. age = 3, fare = 4, survival = 6)
        public static object[,] SortByColumn2D(object[,] array, int columnIndex)
        {
            int rows = array.GetLength(0); //eg (1,jack,22),(2,rose,20) 
            int cols = array.GetLength(1);
            object[][] temp = new object[rows][];//eg (1,jack,22),(2,rose,20) 
            for (int i = 0; i < rows; i++)
            {
                temp[i] = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    temp[i][j] = array[i, j];
                }
            }
            // sort using LINQ
            var sorted = temp.OrderBy(row => Convert.ToDouble(row[columnIndex])).ToArray();
            // rebuild 2d array
            object[,] result = new object[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    result[i, j] = sorted[i][j];
            return result;
        }
        // jagged array sort by column index
        public static object[][] SortByColumnJagged(object[][] array, int columnIndex)
        {
            return array.OrderBy(row => Convert.ToDouble(row[columnIndex])).ToArray();
        }
    }
}
