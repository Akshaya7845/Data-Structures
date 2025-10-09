using System.Collections.Generic;
using System.IO;
using TitanicDataArray.Model;

namespace TitanicDataArray.Controller
{
    public class DataLoader
    {
        public static List<Passenger> LoadPassengersFromCSV(string path)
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
                    // skip 
                }
            }

            return passengers;
        }

        private static string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else current += c;
            }

            result.Add(current);
            return result.ToArray();
        }
    }
}
