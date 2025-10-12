using System;

namespace Models
{
    public class CircularQueue
    {
        private CustomerRequest[] items;
        private int front, rear, count, capacity;

        public CircularQueue(int size)
        {
            capacity = size;
            items = new CustomerRequest[size];
            front = rear = count = 0;
        }

        public void Enqueue(CustomerRequest request)
        {
            if (count == capacity)
            {
               // Console.WriteLine("Circular Queue full! Overwriting oldest request...");
                front = (front + 1) % capacity;
            }
            else
            {
                count++;
            }

            items[rear] = request;
            rear = (rear + 1) % capacity;
        }

        public CustomerRequest Dequeue()
        {
            if (count == 0)
            {
                Console.WriteLine("Circular Queue empty!");
                return null;
            }

            var item = items[front];
            front = (front + 1) % capacity;
            count--;
            return item;
        }

        public bool IsEmpty() => count == 0;

        // to return all items in queue for display/debugging
        public CustomerRequest[] GetAll()
        {
            CustomerRequest[] result = new CustomerRequest[count];
            for (int i = 0; i < count; i++)
            {
                int index = (front + i) % capacity;
                result[i] = items[index];
            }
            return result;
        }
    }
}
