using System;


namespace MovieLinkedListApp.Model
{
    public class CNode
    {
        public Movie Data;
        public CNode Next;

        public CNode(Movie data)
        {
            Data = data;
            Next = null;
        }
    }

    public class CircularLinkedList
    {
        private CNode head;

        public void Insert(Movie data)
        {
            CNode newNode = new CNode(data);
            if (head == null)
            {
                head = newNode;
                head.Next = head;
                return;
            }

            CNode temp = head;
            while (temp.Next != head)
                temp = temp.Next;

            temp.Next = newNode;
            newNode.Next = head;
        }

        public void Traverse()
        {
            if (head == null) return;
            CNode temp = head;
            do
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            } while (temp != head);
        }

        public void Reverse()
        {
            if (head == null || head.Next == head) return; // empty or single node

            CNode prev = null, current = head, next = null;
            CNode first = head;

            do
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            } while (current != first);

            // Fix head
            head.Next = prev;
            head = prev;

            // Print reversed list
            Console.WriteLine("\n Reversed Circular Linked List:");
            CNode temp = head;
            do
            {
                Console.WriteLine($"{temp.Data.Series_Title} ({temp.Data.Released_Year}) {temp.Data.IMDB_Rating}");
                temp = temp.Next;
            } while (temp != head);
        }


        public void Delete(string title)
        {
            if (head == null) return;

            CNode temp = head, prev = null;
            do
            {
                if (temp.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    if (prev == null)
                    {
                        CNode last = head;
                        while (last.Next != head)
                            last = last.Next;
                        head = head.Next;
                        last.Next = head;
                    }
                    else
                    {
                        prev.Next = temp.Next;
                    }
                    return;
                }
                prev = temp;
                temp = temp.Next;
            } while (temp != head);
        }

        public void FindTopRated(int start, int end)
        {
            if (head == null) return;

            double max = double.MinValue;
            CNode temp = head;
            do
            {
                if (temp.Data.Released_Year >= start && temp.Data.Released_Year <= end)
                    max = Math.Max(max, temp.Data.IMDB_Rating);
                temp = temp.Next;
            } while (temp != head);

            temp = head;
            Console.WriteLine($"\nTop Rated Movies ({start}-{end}):");
            do
            {
                if (temp.Data.IMDB_Rating == max)
                    Console.WriteLine(temp.Data);
                temp = temp.Next;
            } while (temp != head);
        }
    } }    