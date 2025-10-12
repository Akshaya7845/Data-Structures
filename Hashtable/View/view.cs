using System;
using System.Collections.Generic;
using Hashing.Model;

namespace Hashing.View
{
    public class CustomerDisplay
    {
        public void DisplayChainedResults(List<Shopper> results)
        {
            Console.WriteLine("\n chained hash lookup results");
            if (results.Count == 0)
            {
                Console.WriteLine("no matching records found.");
                return;
            }

            foreach (var shopper in results)
                Console.WriteLine(shopper);
        }

        public void DisplayProbingResult(Shopper result)
        {
            Console.WriteLine("\n linear probing hash lookup result");
            if (result == null)
            {
                Console.WriteLine("no matching customer found.");
                return;
            }

            Console.WriteLine(result);
        }
    }
}
