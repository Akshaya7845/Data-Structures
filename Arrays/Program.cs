using System;
using System.Collections.Generic;
using TitanicDataArray.Model;
using TitanicDataArray.Controller;
using TitanicDataArray.View;

namespace TitanicDataArray
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "Titanic DataSet Array.csv";
            List<Passenger> passengers = DataLoader.LoadPassengersFromCSV(filePath);
//1d,2d,jagged array:
            ArrayManager arrayManager = new ArrayManager();
            arrayManager.CreateArrays(passengers);
            DisplayManager.Show1DArray(arrayManager.Names, arrayManager.Ages);//1d array name and age shown
            DisplayManager.Show2DArray(arrayManager.RectArray);//2d array
            DisplayManager.ShowJaggedArray(arrayManager.JaggedArray);
//search operations:
              //linear search
            string searchName = "Davies, Mr. John Samuel";
            int linearIndex1D = SearchManager.LinearSearch1D(arrayManager.Names, searchName);
            DisplayManager.ShowSearchResult(linearIndex1D, "1D Linear Search");
            int linearIndex2D = SearchManager.LinearSearch2D(arrayManager.RectArray, searchName);
            DisplayManager.ShowSearchResult(linearIndex2D, "2D Linear Search");
            int linearIndexJagged = SearchManager.LinearSearchJagged(arrayManager.JaggedArray, searchName);
            DisplayManager.ShowSearchResult(linearIndexJagged, "Jagged Linear Search");
            // binary search
            int binaryIndex1D = SearchManager.BinarySearch1D(arrayManager.Names, searchName);
            DisplayManager.ShowSearchResult(binaryIndex1D, "1D Binary Search");
            int binaryIndex2D = SearchManager.BinarySearch2D(arrayManager.RectArray, searchName);
            DisplayManager.ShowSearchResult(binaryIndex2D, "2D Binary Search");
            int binaryIndexJagged = SearchManager.BinarySearchJagged(arrayManager.JaggedArray, searchName);
            DisplayManager.ShowSearchResult(binaryIndexJagged, "Jagged Binary Search");
//sorting operations:
            DisplayManager.ShowMessage("Sorting 1D Arrays by Age | Column: Age");
            SortManager.SortByAge1D(arrayManager.Ages, arrayManager.Names);
            DisplayManager.Show1DArray(arrayManager.Names, arrayManager.Ages);
            DisplayManager.ShowMessage("Sorting 2D Rectangular Array by Age | Column: 3");
            object[,] sorted2D = SortManager.SortByColumn2D(arrayManager.RectArray, 3);// here 3 ,ie.age is present in 3rd column
            DisplayManager.Show2DArray(sorted2D);
            DisplayManager.ShowMessage("Sorting Jagged Array by Fare | Column: 4");//here 4 ,ie. fare is prsent in 4th column
            object[][] sortedJagged = SortManager.SortByColumnJagged(arrayManager.JaggedArray, 4);
            DisplayManager.ShowJaggedArray(sortedJagged);
//frequency analysis
            DisplayManager.ShowMessage("Frequency Analysis (Survival by Class and Gender):");
            FrequencyAnalyzer.AnalyzeSurvivalByClassGender(passengers);
            Console.WriteLine("\nFinished");
        }
    }
}
