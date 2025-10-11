using System;

namespace MovieLinkedListApp.Model
{
    public class SNode
    {
        public Movie Data;
        public SNode Next;
        //constructor
        public SNode(Movie data)
        {
            Data = data; //example: movie1-->movie2
            Next = null;//now only we created a node so next set as null 
        }
    }

    public class SinglyLinkedList
    {
        private SNode head;//first node in the linked list 
        //insert function method
        public void Insert(Movie data)
        {
            SNode newNode = new SNode(data);
            //it check node is empty are not if it empty set as new node for head
            if (head == null)
            {
                head = newNode;
                return;
            }
            //head is there it keep on moving to reach tail in linked list
            SNode temp = head;
            while (temp.Next != null)
                temp = temp.Next;
            // here the last node reached here we can add the insert new node 
            temp.Next = newNode;
        }
        //it print all movies
        public void Traverse()
        {
            SNode temp = head;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }
        //reverse the list like a->b->c to c->b->a
        public void Reverse()
        {
            SNode prev = null, current = head, next = null;
            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next; // this lines reverse the next node and then the previous node become new node
            }
            head = prev;
            SNode temp = head;
            while (temp != null)
            {
                Console.WriteLine($"{temp.Data.Series_Title} ({temp.Data.Released_Year}) {temp.Data.IMDB_Rating}");
                temp = temp.Next;
            }
        }
        //t search until it reach the title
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
                head = head.Next;//if it is in the ead to move the head to next
                return;
            }
            SNode temp = head;
            while (temp.Next != null && !temp.Next.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                temp = temp.Next;

            if (temp.Next != null)
                temp.Next = temp.Next.Next;
        }

        public void FindTopRated(int startYear, int endYear)
        {   // lets take the max rating movie from the list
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
