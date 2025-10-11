using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FlightMap.Models
{
	public class FlightNetwork
	{
		private readonly Dictionary<string, List<FlightRoute>> _connections = new(StringComparer.OrdinalIgnoreCase);

		public void AddConnection(FlightRoute route)
		{
			if (route == null || string.IsNullOrWhiteSpace(route.SourceId) || string.IsNullOrWhiteSpace(route.DestinationId))
				return;

			if (!_connections.TryGetValue(route.SourceId, out var routes))
			{
				routes = new List<FlightRoute>();
				_connections[route.SourceId] = routes;
			}
			routes.Add(route);

			if (!_connections.ContainsKey(route.DestinationId))
				_connections[route.DestinationId] = new List<FlightRoute>();
		}

		public IEnumerable<string> GetAirports => _connections.Keys;

		public IEnumerable<FlightRoute> GetConnectionsFrom(string airportId)
		{
			return _connections.TryGetValue(airportId, out var list) ? list : Enumerable.Empty<FlightRoute>();
		}

		public int TotalAirports => _connections.Count;
		public int TotalRoutes => _connections.Values.Sum(routes => routes.Count);

		public static FlightNetwork LoadFromCsv(string filePath, int maxLines = int.MaxValue)
		{
			var network = new FlightNetwork();
			using var reader = new StreamReader(filePath);
			var header = reader.ReadLine(); // skip header

			if (header == null) return network;

			int count = 0;
			string line;

			while ((line = reader.ReadLine()) != null && count < maxLines)
			{
				if (string.IsNullOrWhiteSpace(line)) continue;

				var fields = ParseCsvLine(line);
				if (fields.Length < 9) continue;

				var route = new FlightRoute
				{
					Airline = fields[0].Trim(),
					AirlineCode = fields[1].Trim(),
					Source = fields[2].Trim(),
					SourceId = fields[3].Trim(),
					Destination = fields[4].Trim(),
					DestinationId = fields[5].Trim(),
					Codeshare = fields[6].Trim(),
					Aircraft = fields[8].Trim()
				};

				route.Stops = int.TryParse(fields[7].Trim(), out int stops) ? Math.Max(0, stops) : 0;

				network.AddConnection(route);
				count++;
			}

			return network;
		}

		private static string[] ParseCsvLine(string line)
		{
			var result = new List<string>();
			var current = new System.Text.StringBuilder();
			bool inQuotes = false;

			for (int i = 0; i < line.Length; i++)
			{
				char c = line[i];

				if (c == '"')
				{
					if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
					{
						current.Append('"');
						i++;
					}
					else
					{
						inQuotes = !inQuotes;
					}
				}
				else if (c == ',' && !inQuotes)
				{
					result.Add(current.ToString());
					current.Clear();
				}
				else
				{
					current.Append(c);
				}
			}

			result.Add(current.ToString());
			return result.ToArray();
		}
	}
}
