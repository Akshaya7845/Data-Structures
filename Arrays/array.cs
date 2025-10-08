using System;
using System.IO;
using System.Collections.Generic;

namespace TitanicDataArray
{
    public class Passenger
    {
        public int PassengerId { get; set; }
        public int Survived { get; set; }
        public int Pclass { get; set; }
        public string Name { get; set; }
        public string Sex { get; set; }
        public double Age { get; set; }
        public int SibSp { get; set; }
        public int Parch { get; set; }
        public string Ticket { get; set; }
        public double Fare { get; set; }
        public string Cabin { get; set; }
        public string Embarked { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "Titanic DataSet Array.csv";

            List<Passenger> passengers = LoadPassengersFromCSV(filePath);
            int n = passengers.Count;
            int[] ids = new int[n];
            string[] names = new string[n];
            string[] sexes = new string[n];
            double[] ages = new double[n];
            double[] fares = new double[n];
            int[] pclasses = new int[n];
            int[] survived = new int[n];

            for (int i = 0; i < n; i++)
            {
                ids[i] = passengers[i].PassengerId;
                names[i] = passengers[i].Name;
                sexes[i] = passengers[i].Sex;
                ages[i] = passengers[i].Age;
                fares[i] = passengers[i].Fare;
                pclasses[i] = passengers[i].Pclass;
                survived[i] = passengers[i].Survived;
            }
            object[,] rectArray = new object[n, 7];
            for (int i = 0; i < n; i++)
            {
                rectArray[i, 0] = ids[i];
                rectArray[i, 1] = names[i];
                rectArray[i, 2] = sexes[i];
                rectArray[i, 3] = ages[i];
                rectArray[i, 4] = fares[i];
                rectArray[i, 5] = pclasses[i];
                rectArray[i, 6] = survived[i];
            }
            object[][] jaggedArray = new object[n][];
            for (int i = 0; i < n; i++)
            {
                jaggedArray[i] = new object[]
                {
                    ids[i],
                    names[i],
                    sexes[i],
                    ages[i],
                    fares[i],
                    pclasses[i],
                    survived[i]
                };
            }
            Console.WriteLine("1D arrays");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{ids[i]}\t{names[i]}\t{sexes[i]}\t{ages[i]}\t{fares[i]}\t{pclasses[i]}\t{survived[i]}");
            }

            Console.WriteLine("\n2D- rectangular array");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < 7; j++)
                    Console.Write($"{rectArray[i, j]}\t");
                Console.WriteLine();
            }

            Console.WriteLine("\njagged array");
            for (int i = 0; i < n; i++)
            {
                foreach (var val in jaggedArray[i])
                    Console.Write($"{val}\t");
                Console.WriteLine();
            }
        }
        static List<Passenger> LoadPassengersFromCSV(string path)
        {
            var passengers = new List<Passenger>();
            var lines = File.ReadAllLines(path);
            bool isFirstLine = true;

            foreach (var line in lines)
            {
                if (isFirstLine) { isFirstLine = false; continue; }

                var parts = ParseCsvLine(line);

                try
                {
                    var p = new Passenger
                    {
                        PassengerId = int.Parse(parts[0]),
                        Survived = int.Parse(parts[1]),
                        Pclass = int.Parse(parts[2]),
                        Name = parts[3].Trim('"'),
                        Sex = parts[4],
                        Age = string.IsNullOrWhiteSpace(parts[5]) ? 0 : double.Parse(parts[5]),
                        SibSp = int.Parse(parts[6]),
                        Parch = int.Parse(parts[7]),
                        Ticket = parts[8],
                        Fare = string.IsNullOrWhiteSpace(parts[9]) ? 0 : double.Parse(parts[9]),
                        Cabin = parts[10],
                        Embarked = parts[11]
                    };
                    passengers.Add(p);
                }
                catch
                {
                    Console.WriteLine($"error: {line}");
                }
            }

            return passengers;
        }
        static string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '"')
                    inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else
                    current += c;
            }

            result.Add(current);
            return result.ToArray();
        }
    }
}
