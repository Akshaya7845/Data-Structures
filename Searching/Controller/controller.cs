using System;
using System.Collections.Generic;
using Models;

public class SearchController
{
    // linear search
    public Passenger LinearSearchPassenger(List<Passenger> passengers, string name)
    {
        foreach (var p in passengers)
        {
            if (p.Name != null && p.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                return p;
        }
        return null;
    }

    // binary search
    public Movie BinarySearchMovieByRating(List<Movie> movies, double rating)
    {
        int left = 0, right = movies.Count - 1;
        while (left <= right)
        {
            int mid = (left + right) / 2;
            if (Math.Abs(movies[mid].IMDBRating - rating) < 0.001)
                return movies[mid];
            else if (movies[mid].IMDBRating > rating)
                left = mid + 1;
            else
                right = mid - 1;
        }
        return null;
    }

    // jump search transaction by purchase amount 
    public Transaction JumpSearchTransaction(List<Transaction> transactions, double amount)
    {
        int n = transactions.Count;
        int step = (int)Math.Floor(Math.Sqrt(n));
        int prev = 0;

        // finding the block where element is present
        while (prev < n && transactions[Math.Min(step, n) - 1].PurchaseAmount < amount)
        {
            prev = step;
            step += (int)Math.Floor(Math.Sqrt(n));
            if (prev >= n)
                return null;
        }

        // linear search within identified block
        for (int i = prev; i < Math.Min(step, n); i++)
        {
            if (Math.Abs(transactions[i].PurchaseAmount - amount) < 0.001)
                return transactions[i];
        }
        return null;
    }
}
