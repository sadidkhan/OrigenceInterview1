using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ParkingSpot
    {
        public int SpotNumber { get; set; }
        public bool IsOccupied { get; set; }
        public Vehicle? ParkedVehicle { get; set; } = new Vehicle();
        public int FloorNumber { get; set; }
        public decimal ParkingRate { get; set; } = 10.0m;
    }
}
