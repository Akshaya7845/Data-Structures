using System;
using System.Collections.Generic;
using Models;

public class SearchView
{
    public void ShowPassenger(Passenger p)
    {
        if (p == null)
            Console.WriteLine("Passenger not found.");
        else
            Console.WriteLine($"Passenger Found: {p.Name}, Age: {p.Age}, Sex: {p.Sex}, Ticket: {p.Ticket}");
    }

    public void ShowMovie(Movie m)
    {
        if (m == null)
            Console.WriteLine("Movie not found.");
        else
            Console.WriteLine($"Movie Found: {m.SeriesTitle} ({m.ReleasedYear}), IMDb Rating: {m.IMDBRating}");
    }

    public void ShowTransaction(Transaction t)
    {
        if (t == null)
            Console.WriteLine("Transaction not found.");
        else
            Console.WriteLine($"Transaction Found: ID={t.TransactionID}, User={t.UserName}, Amount={t.PurchaseAmount:C}");
    }
}
