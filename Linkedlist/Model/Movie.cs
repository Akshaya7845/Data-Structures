using System;

namespace MovieLinkedListApp.Model
{
    public class Movie
    {
        public string Series_Title { get; set; }
        public int Released_Year { get; set; }
        public string Genre { get; set; }
        public double IMDB_Rating { get; set; }
        public string Director { get; set; }

        public Movie(string title, int year, string genre, double rating, string director)
        {
            Series_Title = title;
            Released_Year = year;
            Genre = genre;
            IMDB_Rating = rating;
            Director = director;
        }

        public override string ToString()
        {
            return $"{Series_Title} ({Released_Year}) | {Genre} | Rating: {IMDB_Rating} | Dir: {Director}";
        }
    }
}

