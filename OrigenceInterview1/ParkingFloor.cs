using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ParkingFloor
    {
        public List<ParkingSpot> ParkingSpots { get; set; }

        public ParkingFloor(int floorNumber)
        {
            ParkingSpots = new List<ParkingSpot>();
            for (int i = 1; i <= 30; i++)
            {
                ParkingSpots.Add(new ParkingSpot { SpotNumber = i, IsOccupied = false, FloorNumber = floorNumber });
            }
        }
    }
}
