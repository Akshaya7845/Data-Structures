using System;

namespace MovieLinkedListApp.Model
{
    public class DNode
    {
        public Movie Data;//node
        public DNode Prev;//node before
        public DNode Next;//node after
        //constructor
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
        {   //if head become null thn set as newnode =head
            DNode newNode = new DNode(data);
            if (head == null)
            {
                head = newNode;
                return;
            }
            //if head is not null then the it loops until it reach the end node
            DNode temp = head;
            while (temp.Next != null)
                temp = temp.Next;

            temp.Next = newNode;
            newNode.Prev = temp;
        }//first to last forward it print data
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
            //first go to lat node 
            DNode temp = head;
            while (temp.Next != null)
                temp = temp.Next;
            //then loops start from last to first
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Prev;
            }
        }

        public void Reverse()
        {
            DNode current = head, temp = null;

            // swap next and prev for each node
            while (current != null)
            {
                temp = current.Prev;
                current.Prev = current.Next;
                current.Next = temp;
                current = current.Prev; // move to next node which is actually the previous
            }

            // fix head if list is not empty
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