using System;
using MovieLinkedListApp.Model;

namespace MovieLinkedListApp.View
{
    public class MovieView
    {
        public void ShowMenu()
        {
            Console.WriteLine("\n---------Movie Linked List System-----------");
            Console.WriteLine("1. Insert Movie");
            Console.WriteLine("2. Delete Movie");
            Console.WriteLine("3. Traverse");
            Console.WriteLine("4. Reverse List");
            Console.WriteLine("5. Search Movie");
            Console.WriteLine("6. Find Top Rated (By Year Range)");
            Console.WriteLine("7. Exit");
            Console.Write("Choose option: ");
        }

        public Movie GetMovieInput()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();
            Console.Write("Year: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Genre: ");
            string genre = Console.ReadLine();
            Console.Write("Rating: ");
            double rating = double.Parse(Console.ReadLine());
            Console.Write("Director: ");
            string director = Console.ReadLine();
            return new Movie(title, year, genre, rating, director);
        }

        public string GetTitleInput()
        {
            Console.Write("Enter movie title: ");
            return Console.ReadLine();
        }
    }
}