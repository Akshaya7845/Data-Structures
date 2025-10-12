using System;
using System.Collections.Generic;

namespace SocialGraphApp.Model
{
    public class SocialNetwork
    {
        public List<int> People { get; set; } = new List<int>();
        public Dictionary<int, List<(int, int)>> ConnectionsList { get; set; } = new Dictionary<int, List<(int, int)>>();
        public int[,] ConnectionsMatrix { get; set; }

        public void AddPerson(int id)
        {
            if (!People.Contains(id))
                People.Add(id);
        }

        public void ConnectPeople(int from, int to, int weight = 1)
        {
            if (!ConnectionsList.ContainsKey(from))
                ConnectionsList[from] = new List<(int, int)>();

            ConnectionsList[from].Add((to, weight));
        }

        public void BuildConnectionsMatrix()
        {
            int n = People.Count;
            ConnectionsMatrix = new int[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    ConnectionsMatrix[i, j] = 0;

            foreach (var source in ConnectionsList)
            {
                foreach (var (target, weight) in source.Value)
                {
                    int i = People.IndexOf(source.Key);
                    int j = People.IndexOf(target);
                    ConnectionsMatrix[i, j] = weight;
                }
            }
        }

        public List<int> BreadthFirstSearch(int start)
        {
            var visited = new HashSet<int>();
            var queue = new Queue<int>();
            var result = new List<int>();

            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                result.Add(current);

                if (ConnectionsList.ContainsKey(current))
                {
                    foreach (var (neighbor, _) in ConnectionsList[current])
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }
            return result;
        }

        public List<int> DepthFirstSearch(int start)
        {
            var visited = new HashSet<int>();
            var result = new List<int>();
            DFSHelper(start, visited, result);
            return result;
        }

        private void DFSHelper(int current, HashSet<int> visited, List<int> result)
        {
            visited.Add(current);
            result.Add(current);

            if (ConnectionsList.ContainsKey(current))
            {
                foreach (var (neighbor, _) in ConnectionsList[current])
                {
                    if (!visited.Contains(neighbor))
                        DFSHelper(neighbor, visited, result);
                }
            }
        }

        public (List<int> path, int distance) FindShortestPath(int source, int destination)
        {
            var distances = new Dictionary<int, int>();
            var previous = new Dictionary<int, int>();
            var queue = new SortedSet<(int distance, int node)>();

            foreach (var person in People)
            {
                distances[person] = int.MaxValue;
                previous[person] = -1;
            }

            distances[source] = 0;
            queue.Add((0, source));

            while (queue.Count > 0)
            {
                var (currentDistance, currentNode) = queue.Min;
                queue.Remove(queue.Min);

                if (currentNode == destination) break;

                if (ConnectionsList.ContainsKey(currentNode))
                {
                    foreach (var (neighbor, weight) in ConnectionsList[currentNode])
                    {
                        int tentative = currentDistance + weight;
                        if (tentative < distances[neighbor])
                        {
                            queue.Remove((distances[neighbor], neighbor));
                            distances[neighbor] = tentative;
                            previous[neighbor] = currentNode;
                            queue.Add((tentative, neighbor));
                        }
                    }
                }
            }

            var path = new List<int>();
            for (int at = destination; at != -1; at = previous[at])
                path.Insert(0, at);

            return (path, distances[destination]);
        }
    }
}
