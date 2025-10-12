using System;
using System.Collections.Generic;
using Hashing.Model;

namespace Hashing.Controller
{
    public class PurchaseHashManager
    {
        private const int TABLE_CAPACITY = 4000;
        private List<Shopper>[] linkedHashTable;
        private Shopper[] probingTable;

        public PurchaseHashManager()
        {
            linkedHashTable = new List<Shopper>[TABLE_CAPACITY];
            probingTable = new Shopper[TABLE_CAPACITY];
        }

        private int GenerateHash(int key)
        {
            return key % TABLE_CAPACITY;
        }

        // ---------- separate chaining ----------
        public void AddWithChaining(Shopper customer)
        {
            int index = GenerateHash(customer.CustomerId);
            if (linkedHashTable[index] == null)
                linkedHashTable[index] = new List<Shopper>();

            linkedHashTable[index].Add(customer);
        }

        public List<Shopper> FindInChaining(int id)
        {
            int index = GenerateHash(id);
            var matches = new List<Shopper>();

            if (linkedHashTable[index] != null)
            {
                foreach (var shopper in linkedHashTable[index])
                {
                    if (shopper.CustomerId == id)
                        matches.Add(shopper);
                }
            }
            return matches;
        }

        // ---------- open addressing linear probing ----------
        public void AddWithLinearProbing(Shopper customer)
        {
            int index = GenerateHash(customer.CustomerId);
            int originalIndex = index;

            while (probingTable[index] != null && probingTable[index].CustomerId != customer.CustomerId)
            {
                index = (index + 1) % TABLE_CAPACITY;
                if (index == originalIndex)
                {
                    Console.WriteLine("Hash table is full.");
                    return;
                }
            }
            probingTable[index] = customer;
        }

        public Shopper FindWithLinearProbing(int id)
        {
            int index = GenerateHash(id);
            int originalIndex = index;

            while (probingTable[index] != null)
            {
                if (probingTable[index].CustomerId == id)
                    return probingTable[index];

                index = (index + 1) % TABLE_CAPACITY;
                if (index == originalIndex)
                    break;
            }

            return null;
        }
    }
}
