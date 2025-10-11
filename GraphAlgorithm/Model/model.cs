using System;

namespace FlightMap.Models
{
    public class FlightRoute
    {
        public string Airline { get; set; }
        public string AirlineCode { get; set; }
        public string Source { get; set; }
        public string SourceId { get; set; }
        public string Destination { get; set; }
        public string DestinationId { get; set; }
        public string Codeshare { get; set; }
        public int Stops { get; set; }
        public string Aircraft { get; set; }

        // Used in pathfinding algorithms as edge weight
        public double Cost => Stops;

        public override string ToString()
        {
            return $"{SourceId} - {DestinationId} (Airline: {Airline}, Stops: {Stops})";
        }
    }
}
