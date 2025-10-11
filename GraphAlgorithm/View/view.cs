using System;
using System.Collections.Generic;
using FlightMap.Models;

namespace FlightMap.Views
{
    public class MapView
    {
        public void ShowOverview(FlightNetwork network)
        {
            Console.WriteLine($"Network Summary: {network.TotalAirports} airports, {network.TotalRoutes} routes\n");
        }

        public void ShowPath(string label, double cost, List<string> path)
        {
            Console.WriteLine($"\n--- {label} ---");

            if (path == null || path.Count == 0 || double.IsInfinity(cost))
            {
                Console.WriteLine("No valid path found.");
                return;
            }

            Console.WriteLine($"Total stops: {cost}");
            Console.WriteLine("Flight path: " + string.Join(" --> ", path));
        }

        public void ShowDeparturesFrom(FlightNetwork network, string airportCode)
        {
            Console.WriteLine($"\nDepartures from {airportCode}:");
            foreach (var route in network.GetConnectionsFrom(airportCode))
            {
                Console.WriteLine($"  {route.SourceId} ->{route.DestinationId} (Stops: {route.Stops}, Airline: {route.Airline})");
            }
        }
    }
}
