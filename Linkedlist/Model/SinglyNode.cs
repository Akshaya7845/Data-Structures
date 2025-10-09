using System;

namespace MovieLinkedListApp.Model
{
    public class SNode
    {
        public Movie Data;
        public SNode Next;

        public SNode(Movie data)
        {
            Data = data;
            Next = null;
        }
    }

    public class SinglyLinkedList
    {
        private SNode head;

        public void Insert(Movie data)
        {
            SNode newNode = new SNode(data);
            if (head == null)
            {
                head = newNode;
                return;
            }

            SNode temp = head;
            while (temp.Next != null)
                temp = temp.Next;

            temp.Next = newNode;
        }

        public void Traverse()
        {
            SNode temp = head;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }

        public void Reverse()
        {
            SNode prev = null, current = head, next = null;
            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }
            head = prev;
            SNode temp = head;
            while (temp != null)
            {
                Console.WriteLine($"{temp.Data.Series_Title} ({temp.Data.Released_Year}) {temp.Data.IMDB_Rating}");
                temp = temp.Next;
            }
        }

        public SNode Search(string title)
        {
            SNode temp = head;
            while (temp != null)
            {
                if (temp.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                    return temp;
                temp = temp.Next;
            }
            return null;
        }

        public void Delete(string title)
        {
            if (head == null) return;

            if (head.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                head = head.Next;
                return;
            }

            SNode temp = head;
            while (temp.Next != null && !temp.Next.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                temp = temp.Next;

            if (temp.Next != null)
                temp.Next = temp.Next.Next;
        }

        public void FindTopRated(int startYear, int endYear)
        {
            double max = double.MinValue;
            SNode temp = head;
            while (temp != null)
            {
                if (temp.Data.Released_Year >= startYear && temp.Data.Released_Year <= endYear)
                    if (temp.Data.IMDB_Rating > max)
                        max = temp.Data.IMDB_Rating;
                temp = temp.Next;
            }

            temp = head;
            Console.WriteLine($"\nTop Rated Movies between {startYear}-{endYear}:");
            while (temp != null)
            {
                if (temp.Data.IMDB_Rating == max)
                    Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }
    }
}