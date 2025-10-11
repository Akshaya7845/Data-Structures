using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Models;

public static class DataLoader
{
    public static List<Passenger> LoadPassengers(string path)
    {
        var list = new List<Passenger>();
        using (var reader = new StreamReader(path))
        {
            string header = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = ParseCsvLine(line);

                // safe parsing with fallback values
                int passengerId = 0;
                int.TryParse(values[0], out passengerId);

                int survived = 0;
                int.TryParse(values[1], out survived);

                int pclass = 0;
                int.TryParse(values[2], out pclass);

                string name = values[3].Trim('"');

                string sex = values[4];

                double? age = null;
                if (double.TryParse(values[5], NumberStyles.Any, CultureInfo.InvariantCulture, out double ageVal))
                    age = ageVal;

                int sibSp = 0;
                int.TryParse(values[6], out sibSp);

                int parch = 0;
                int.TryParse(values[7], out parch);

                string ticket = values[8];

                double fare = 0;
                double.TryParse(values[9], NumberStyles.Any, CultureInfo.InvariantCulture, out fare);

                string cabin = values[10];

                string embarked = values[11];

                list.Add(new Passenger
                {
                    PassengerId = passengerId,
                    Survived = survived,
                    Pclass = pclass,
                    Name = name,
                    Sex = sex,
                    Age = age,
                    SibSp = sibSp,
                    Parch = parch,
                    Ticket = ticket,
                    Fare = fare,
                    Cabin = cabin,
                    Embarked = embarked
                });
            }
        }
        return list;
    }

    public static List<Movie> LoadMovies(string path)
    {
        var list = new List<Movie>();
        using (var reader = new StreamReader(path))
        {
            string header = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = ParseCsvLine(line);

                int releasedYear = 0;
                int.TryParse(values[2], out releasedYear);

                double imdbRating = 0;
                double.TryParse(values[6], NumberStyles.Any, CultureInfo.InvariantCulture, out imdbRating);

                int metaScore = 0;
                int.TryParse(values[8], out metaScore);

                int noOfVotes = 0;
                int.TryParse(values[14], out noOfVotes);

                list.Add(new Movie
                {
                    PosterLink = values[0],
                    SeriesTitle = values[1],
                    ReleasedYear = releasedYear,
                    Certificate = values[3],
                    Runtime = values[4],
                    Genre = values[5],
                    IMDBRating = imdbRating,
                    Overview = values[7],
                    MetaScore = metaScore,
                    Director = values[9],
                    Star1 = values[10],
                    Star2 = values[11],
                    Star3 = values[12],
                    Star4 = values[13],
                    NoOfVotes = noOfVotes,
                    Gross = values[15]
                });
            }
        }
        return list;
    }

    public static List<Transaction> LoadTransactions(string path)
    {
        var list = new List<Transaction>();
        using (var reader = new StreamReader(path))
        {
            string header = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = ParseCsvLine(line);

                int transactionId = 0;
                int.TryParse(values[0], out transactionId);

                string userName = values[1];

                int age = 0;
                int.TryParse(values[2], out age);

                string country = values[3];

                string productCategory = values[4];

                double purchaseAmount = 0;
                double.TryParse(values[5], NumberStyles.Any, CultureInfo.InvariantCulture, out purchaseAmount);

                string paymentMethod = values[6];

                DateTime transactionDate = DateTime.MinValue;
                DateTime.TryParse(values[7], out transactionDate);

                list.Add(new Transaction
                {
                    TransactionID = transactionId,
                    UserName = userName,
                    Age = age,
                    Country = country,
                    ProductCategory = productCategory,
                    PurchaseAmount = purchaseAmount,
                    PaymentMethod = paymentMethod,
                    TransactionDate = transactionDate
                });
            }
        }
        return list;
    }

    // csv parser for splitting by commas considering quotes
    private static List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        string value = "";

        foreach (char c in line)
        {
            if (c == '"' && !inQuotes)
            {
                inQuotes = true;
                continue;
            }
            else if (c == '"' && inQuotes)
            {
                inQuotes = false;
                continue;
            }

            if (c == ',' && !inQuotes)
            {
                result.Add(value);
                value = "";
            }
            else
            {
                value += c;
            }
        }
        result.Add(value);
        return result;
    }
}
