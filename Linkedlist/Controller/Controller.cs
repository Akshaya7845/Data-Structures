using MovieLinkedListApp.Model;
using MovieLinkedListApp.View;
using System;
using System.Collections.Generic;
using System.IO;

namespace MovieLinkedListApp.Controller
{
    public class MovieController
    {   //objects
        private MovieView view = new MovieView();
        private SinglyLinkedList singly = new SinglyLinkedList();
        private DoublyLinkedList doubly = new DoublyLinkedList();
        private CircularLinkedList circular = new CircularLinkedList();
        //constructor
        public MovieController()
        {
            string csvPath = "movies.csv";//file path set
            LoadMoviesFromCsv(csvPath);
        }

        private void LoadMoviesFromCsv(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"CSV file not found at: {filePath}");
                return;
            }

            Console.WriteLine("Loading movies from CSV...");

            var lines = File.ReadAllLines(filePath);
            // skip header line
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = SafeSplitCsv(lines[i]);


                try
                {
                    // parse only required columns
                    string title = parts[1].Trim();
                    int year = int.Parse(parts[2].Trim());
                    string genre = parts[5].Trim();
                    double rating = double.Parse(parts[6].Trim());
                    string director = parts[9].Trim();

                    var movie = new Movie(title, year, genre, rating, director);

                    singly.Insert(movie);
                    doubly.Insert(movie);
                    circular.Insert(movie);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Skipping invalid row {i + 1}: {ex.Message}");
                }
            }

            Console.WriteLine("Movies loaded successfully!\n");
        }
        private string[] SafeSplitCsv(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            string current = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    // toggle the inquotes flag
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    // field separator only if not inside quotes
                    result.Add(current.Trim().Trim('"'));
                    current = "";
                }
                else
                {
                    current += c;
                }
            }

            // add the last field
            result.Add(current.Trim().Trim('"'));

            return result.ToArray();
        }


        public void Run()
        {
            while (true)
            {
                view.ShowMenu();
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        var movie = view.GetMovieInput();
                        singly.Insert(movie);
                        doubly.Insert(movie);
                        circular.Insert(movie);
                        break;

                    case 2:
                        string del = view.GetTitleInput();
                        singly.Delete(del);
                        doubly.Delete(del);
                        circular.Delete(del);
                        break;

                    case 3:
                        Console.WriteLine("\nSingly List:"); singly.Traverse();
                        Console.WriteLine("-----------------------------------------------------------------");
                        Console.WriteLine("\nDoubly List:"); doubly.TraverseForward();
                        Console.WriteLine("-----------------------------------------------------------------");
                        Console.WriteLine("\nCircular List:"); circular.Traverse();
                        break;

                    case 4:
                        singly.Reverse();
                        Console.WriteLine("-----------------------------------------------------------------");
                        doubly.Reverse();
                        Console.WriteLine("-----------------------------------------------------------------");
                        circular.Reverse();
                        Console.WriteLine("Lists Reversed!");
                        break;

                    case 5:
                        string find = view.GetTitleInput();
                        var found = singly.Search(find);
                        Console.WriteLine(found != null ? found.Data.ToString() : "Movie not found.");
                        break;

                    case 6:
                        Console.Write("Start Year: ");
                        int s = int.Parse(Console.ReadLine());
                        Console.Write("End Year: ");
                        int e = int.Parse(Console.ReadLine());
                        singly.FindTopRated(s, e);
                        doubly.FindTopRated(s, e);
                        circular.FindTopRated(s, e);
                        break;

                    case 7:
                        return;

                    default:
                        Console.WriteLine("Invalid Option!");
                        break;
                }
            }
        }
    }
}

