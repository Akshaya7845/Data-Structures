using System;
using System.Collections.Generic;
using Models;

class Program
{
    static void Main()
    {
        var controller = new SearchController();
        var view = new SearchView();

        // load datasets
        var passengers = DataLoader.LoadPassengers("Titanic DataSet Array.csv");
        var movies = DataLoader.LoadMovies("movies.csv");
        var transactions = DataLoader.LoadTransactions("ecommerce_transactions.csv");

        Console.WriteLine("Datasets loaded.");

        // --- linear search for passenger ---
        Console.Write("Enter passenger name to search (Linear Search): ");
        string passengerName = Console.ReadLine();
        var passengerResult = controller.LinearSearchPassenger(passengers, passengerName);
        view.ShowPassenger(passengerResult);

        // --- binary search for movie by IMDb Rating ---
        // sort movies descending by IMDB rating
        movies.Sort((m1, m2) => m2.IMDBRating.CompareTo(m1.IMDBRating));

        Console.Write("Enter movie IMDb rating to search (Binary Search): ");
        if (double.TryParse(Console.ReadLine(), out double movieRating))
        {
            var movieResult = controller.BinarySearchMovieByRating(movies, movieRating);
            view.ShowMovie(movieResult);
        }
        else
        {
            Console.WriteLine("Invalid rating input.");
        }

        // --- jump search for transaction by purchase amount ---
        // Sort transactions ascending by PurchaseAmount
        transactions.Sort((t1, t2) => t1.PurchaseAmount.CompareTo(t2.PurchaseAmount));

        Console.Write("Enter purchase amount to search (Jump Search): ");
        if (double.TryParse(Console.ReadLine(), out double purchaseAmount))
        {
            var transactionResult = controller.JumpSearchTransaction(transactions, purchaseAmount);
            view.ShowTransaction(transactionResult);
        }
        else
        {
            Console.WriteLine("Invalid purchase amount input.");
        }
    }
}
