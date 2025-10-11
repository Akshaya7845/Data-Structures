using System;
using FlightMap.Models;
using FlightMap.Controllers;
using FlightMap.Views;

namespace FlightMap
{
    class MainEntry
    {
        static void Main()
        {
            Console.WriteLine("FlightMap — Pathfinding Demo (Dijkstra & A*)\n");

            string dataPath = "routes.csv";

            var flightGraph = FlightNetwork.LoadFromCsv(dataPath);
            var routeFinder = new PathFinder(flightGraph);
            var ui = new MapView();

            ui.ShowOverview(flightGraph);

            Console.Write("Enter source airport ID: ");
            var sourceId = Console.ReadLine()?.Trim();
            Console.Write("Enter destination airport ID: ");
            var destinationId = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(sourceId) || string.IsNullOrWhiteSpace(destinationId))
            {
                Console.WriteLine("Source/destination required. Exiting.");
                return;
            }

            var (djDistance, djPath) = routeFinder.FindShortestPath(sourceId, destinationId);
            ui.ShowPath("Dijkstra (Min Stops)", djDistance, djPath);

            Func<string, string, double> heuristicFunc = (from, to) => 0.0;
            var (astarDistance, astarPath) = routeFinder.FindPathAStar(sourceId, destinationId, heuristicFunc);
            ui.ShowPath("A* (Heuristic)", astarDistance, astarPath);
        }
    }
}
