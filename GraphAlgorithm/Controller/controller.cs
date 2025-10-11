using System;
using System.Collections.Generic;
using System.Linq;
using FlightMap.Models;

namespace FlightMap.Controllers
{
    public class PathFinder
    {
        private FlightNetwork _network;

        public PathFinder(FlightNetwork network)
        {
            _network = network ?? throw new ArgumentNullException(nameof(network));
        }

        // Finds shortest path using Dijkstra's algorithm
        public (double cost, List<string> path) FindShortestPath(string startId, string endId)
        {
            if (string.IsNullOrWhiteSpace(startId) || string.IsNullOrWhiteSpace(endId))
                return (double.PositiveInfinity, new List<string>());

            var distances = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var previous = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Initialize distances
            foreach (var airport in _network.GetAirports)
                distances[airport] = double.PositiveInfinity;

            if (!distances.ContainsKey(startId) || !distances.ContainsKey(endId))
                return (double.PositiveInfinity, new List<string>());

            distances[startId] = 0;

            var priorityQueue = new SimplePriorityQueue();
            priorityQueue.Enqueue(startId, 0);

            while (priorityQueue.Count > 0)
            {
                var (currentAirport, currentCost) = priorityQueue.Dequeue();
                if (visited.Contains(currentAirport))
                    continue;

                visited.Add(currentAirport);

                if (string.Equals(currentAirport, endId, StringComparison.OrdinalIgnoreCase))
                    break;

                foreach (var route in _network.GetConnectionsFrom(currentAirport))
                {
                    var neighbor = route.DestinationId;
                    double altCost = distances[currentAirport] + route.Cost;

                    if (altCost < (distances.ContainsKey(neighbor) ? distances[neighbor] : double.PositiveInfinity))
                    {
                        distances[neighbor] = altCost;
                        previous[neighbor] = currentAirport;
                        priorityQueue.Enqueue(neighbor, altCost);
                    }
                }
            }

            if (!distances.ContainsKey(endId) || double.IsInfinity(distances[endId]))
                return (double.PositiveInfinity, new List<string>());

            var path = ReconstructPath(previous, startId, endId);
            return (distances[endId], path);
        }

        // A* algorithm: heuristic must be non-negative and admissible
        public (double cost, List<string> path) FindPathAStar(string startId, string endId, Func<string, string, double> heuristic)
        {
            if (heuristic == null)
                heuristic = (a, b) => 0.0;

            var gScore = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var fScore = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var cameFrom = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var closedSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var airport in _network.GetAirports)
            {
                gScore[airport] = double.PositiveInfinity;
                fScore[airport] = double.PositiveInfinity;
            }

            if (!gScore.ContainsKey(startId) || !gScore.ContainsKey(endId))
                return (double.PositiveInfinity, new List<string>());

            gScore[startId] = 0;
            fScore[startId] = heuristic(startId, endId);

            var openSet = new SimplePriorityQueue();
            openSet.Enqueue(startId, fScore[startId]);

            while (openSet.Count > 0)
            {
                var (current, _) = openSet.Dequeue();

                if (string.Equals(current, endId, StringComparison.OrdinalIgnoreCase))
                {
                    var path = ReconstructPath(cameFrom, startId, endId);
                    return (gScore[endId], path);
                }

                closedSet.Add(current);

                foreach (var edge in _network.GetConnectionsFrom(current))
                {
                    var neighbor = edge.DestinationId;
                    if (closedSet.Contains(neighbor))
                        continue;

                    double tentativeG = gScore[current] + edge.Cost;
                    if (tentativeG < gScore[neighbor])
                    {
                        cameFrom[neighbor] = current;
                        gScore[neighbor] = tentativeG;
                        fScore[neighbor] = tentativeG + heuristic(neighbor, endId);
                        openSet.Enqueue(neighbor, fScore[neighbor]);
                    }
                }
            }

            return (double.PositiveInfinity, new List<string>());
        }

        private static List<string> ReconstructPath(Dictionary<string, string> previous, string start, string end)
        {
            var path = new List<string>();
            string current = end;

            while (!string.IsNullOrEmpty(current) && !string.Equals(current, start, StringComparison.OrdinalIgnoreCase))
            {
                path.Add(current);
                if (!previous.TryGetValue(current, out current))
                {
                    path.Clear();
                    return path;
                }
            }

            if (!string.IsNullOrEmpty(current))
                path.Add(start);

            path.Reverse();
            return path;
        }

        // Basic min-priority queue (binary heap) for string keys with double priorities
        private class SimplePriorityQueue
        {
            private readonly List<(string Key, double Priority)> _heap = new();

            public int Count => _heap.Count;

            public void Enqueue(string key, double priority)
            {
                _heap.Add((key, priority));
                HeapifyUp(_heap.Count - 1);
            }

            public (string Key, double Priority) Dequeue()
            {
                if (_heap.Count == 0)
                    return (null, double.PositiveInfinity);

                var root = _heap[0];
                var last = _heap[_heap.Count - 1];
                _heap.RemoveAt(_heap.Count - 1);

                if (_heap.Count > 0)
                {
                    _heap[0] = last;
                    HeapifyDown(0);
                }

                return root;
            }

            private void HeapifyUp(int index)
            {
                while (index > 0)
                {
                    int parent = (index - 1) / 2;
                    if (_heap[parent].Priority <= _heap[index].Priority)
                        break;

                    (_heap[parent], _heap[index]) = (_heap[index], _heap[parent]);
                    index = parent;
                }
            }

            private void HeapifyDown(int index)
            {
                int count = _heap.Count;
                while (true)
                {
                    int left = 2 * index + 1;
                    int right = left + 1;
                    int smallest = index;

                    if (left < count && _heap[left].Priority < _heap[smallest].Priority)
                        smallest = left;
                    if (right < count && _heap[right].Priority < _heap[smallest].Priority)
                        smallest = right;

                    if (smallest == index)
                        break;

                    (_heap[index], _heap[smallest]) = (_heap[smallest], _heap[index]);
                    index = smallest;
                }
            }
        }
    }
}
