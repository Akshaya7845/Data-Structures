using System;

namespace MovieLinkedListApp.Model
{
    public class DNode
    {
        public Movie Data;
        public DNode Prev;
        public DNode Next;

        public DNode(Movie data)
        {
            Data = data;
            Prev = null;
            Next = null;
        }
    }

    public class DoublyLinkedList
    {
        private DNode head;

        public void Insert(Movie data)
        {
            DNode newNode = new DNode(data);
            if (head == null)
            {
                head = newNode;
                return;
            }

            DNode temp = head;
            while (temp.Next != null)
                temp = temp.Next;

            temp.Next = newNode;
            newNode.Prev = temp;
        }

        public void TraverseForward()
        {
            DNode temp = head;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }

        public void TraverseBackward()
        {
            if (head == null) return;

            DNode temp = head;
            while (temp.Next != null)
                temp = temp.Next;

            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Prev;
            }
        }

        public void Reverse()
        {
            DNode current = head, temp = null;

            // Swap next and prev for each node
            while (current != null)
            {
                temp = current.Prev;
                current.Prev = current.Next;
                current.Next = temp;
                current = current.Prev; // move to next node (which is actually the previous)
            }

            // Fix head if list is not empty
            if (temp != null)
                head = temp.Prev;

            // Print reversed list
            Console.WriteLine("\nReversed Doubly Linked List:");
            DNode node = head;
            while (node != null)
            {
                Console.WriteLine($"{node.Data.Series_Title} ({node.Data.Released_Year})  {node.Data.IMDB_Rating}");
                node = node.Next;
            }
        }


        public void Delete(string title)
        {
            if (head == null) return;

            DNode temp = head;
            while (temp != null && !temp.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                temp = temp.Next;

            if (temp == null) return;

            if (temp.Prev != null)
                temp.Prev.Next = temp.Next;
            else
                head = temp.Next;

            if (temp.Next != null)
                temp.Next.Prev = temp.Prev;
        }

        public void FindTopRated(int start, int end)
        {
            double max = double.MinValue;
            DNode temp = head;
            while (temp != null)
            {
                if (temp.Data.Released_Year >= start && temp.Data.Released_Year <= end)
                    max = Math.Max(max, temp.Data.IMDB_Rating);
                temp = temp.Next;
            }

            temp = head;
            Console.WriteLine($"\nTop Rated Movies ({start}-{end}):");
            while (temp != null)
            {
                if (temp.Data.IMDB_Rating == max)
                    Console.WriteLine(temp.Data);
                temp = temp.Next;
            }

        }
    }
}