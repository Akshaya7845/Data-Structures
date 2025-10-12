using System;
using System.Collections.Generic;

namespace SocialGraphApp.View
{
    public class NetworkDisplay
    {
        public void ShowConnectionsList(Dictionary<int, List<(int, int)>> list)
        {
            Console.WriteLine("\nconnections list");
            foreach (var user in list)
            {
                Console.Write($"Person {user.Key}: ");
                foreach (var (neighbor, weight) in user.Value)
                    Console.Write($"{neighbor}({weight}) ");
                Console.WriteLine();
            }
        }

        public void ShowConnectionsMatrix(int[,] matrix, List<int> people)
        {
            Console.WriteLine("\nconnections matrix");
            Console.Write("     ");
            foreach (var p in people) Console.Write($"{p,3}");
            Console.WriteLine();

            for (int i = 0; i < people.Count; i++)
            {
                Console.Write($"{people[i],3}: ");
                for (int j = 0; j < people.Count; j++)
                    Console.Write($"{matrix[i, j],3}");
                Console.WriteLine();
            }
        }

        public void ShowTraversalResult(string method, List<int> nodes)
        {
            Console.WriteLine($"\n{method} traversal: {string.Join(" -> ", nodes)}");
        }

        public void ShowShortestPath(List<int> path, int distance)
        {
            Console.WriteLine($"\nshortest Path - Dijkstra");
            Console.WriteLine($"Path: {string.Join(" -> ", path)}");
            Console.WriteLine($"Total Distance: {distance}");
        }
    }
}
