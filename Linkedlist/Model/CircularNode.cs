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
        {   //if the list is empty, new node becomes head, and points to itself.thaat's what makes it circular.
            CNode newNode = new CNode(data);
            if (head == null)
            {
                head = newNode;
                head.Next = head;
                return;
            }
            //if list already has nodes go to the last node which points back to head
            CNode temp = head;
            while (temp.Next != head)
                temp = temp.Next;
            //add new node at end and connect it back to head
            temp.Next = newNode;
            newNode.Next = head;
        }
        //starting from head print all nodes until we come back to head.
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
            if (head == null || head.Next == head) return; // empty or single node no need to reverse

            CNode prev = null, current = head, next = null;
            CNode first = head;
            //Each node next pointer is reversed the loop stops when it comes back to the first node.
            do
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            } while (current != first);

            // fix head
            head.Next = prev;
            head = prev;

            // print reversed list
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
                {   //if deleting head find the last node update head and fix the last nodes next link.
                    if (prev == null)
                    {
                        CNode last = head;
                        while (last.Next != head)
                            last = last.Next;
                        head = head.Next;
                        last.Next = head;
                    }
                    //if it is not head
                    else
                    {
                        prev.Next = temp.Next;
                    }
                    return;
                }
                //skip the node by updating prev.next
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