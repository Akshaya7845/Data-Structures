using System;
namespace TitanicDataArray.View
{
    public static class DisplayManager
    {
        public static void Show1DArray(string[] names, double[] ages)
        {
            Console.WriteLine("\n1D Array (Name and Age)");
            Console.WriteLine($"{"Name",-30} | {"Age",-5}");//-30,-5 like this all string format specifier
            Console.WriteLine(new string('-', 40));
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine($"{names[i],-30} | {ages[i],-5}");
            }
        }
        public static void Show2DArray(object[,] array)
        {
            Console.WriteLine("\n2D Rectangular Array");
            //it will print header column
            Console.WriteLine($"{"ID",-5} | {"Name",-30} | {"Sex",-7} | {"Age",-5} | {"Fare",-7} | {"Class",-5} | Survived");
            Console.WriteLine(new string('-', 90));
            int rows = array.GetLength(0);
            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine(
                    $"{array[i, 0],-5} | " +   // id
                    $"{array[i, 1],-30} | " +  // name
                    $"{array[i, 2],-7} | " +   // sex
                    $"{array[i, 3],-5} | " +   // age
                    $"{array[i, 4],-7} | " +   // fare
                    $"{array[i, 5],-5} | " +   // class
                    $"{array[i, 6]}"           // survived
                );
            }
        }

        public static void ShowJaggedArray(object[][] array)
        {
            Console.WriteLine("\nJagged Array");
            Console.WriteLine($"{"ID",-5} | {"Name",-30} | {"Sex",-7} | {"Age",-5} | {"Fare",-7} | {"Class",-5} | Survived");
            Console.WriteLine(new string('-', 90));
            foreach (var row in array)
            {
                Console.WriteLine(
                    $"{row[0],-5} | " +   // id
                    $"{row[1],-30} | " +  // name
                    $"{row[2],-7} | " +   // sex
                    $"{row[3],-5} | " +   // age
                    $"{row[4],-7} | " +   // fare
                    $"{row[5],-5} | " +   // class
                    $"{row[6]}"           // survived
                );
            }
        }

        public static void ShowSearchResult(int index, string arrayType)
        {
            if (index == -1)
                Console.WriteLine($"\n Passenger not found in {arrayType}.");
            else
                Console.WriteLine($"\nPassenger found at index {index} in {arrayType}.");
        }

        public static void ShowMessage(string message)
        {
            Console.WriteLine($"\n{message}");
        }
    }
}
