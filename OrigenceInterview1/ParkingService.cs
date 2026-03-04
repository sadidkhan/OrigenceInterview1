using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ParkingService : IParkingService
    {
        public ParkingFloor Floor1 { get; }
        public ParkingFloor Floor2 { get; }
        public ParkingService(ParkingFloor Floor1, ParkingFloor Floor2) { 
            this.Floor1 = Floor1;
            this.Floor2 = Floor2;
        }

        public List<ParkingSpot> GetAllAvailableParkingSpots()
        {
            var availableSpotsinFloor1 = GetAvailableParkingSpotsPerFloor(Floor1);
            var availableSpotsinFloor2 = GetAvailableParkingSpotsPerFloor(Floor2);
            var availableSpots = new List<ParkingSpot>();
            availableSpots.AddRange(availableSpotsinFloor1);
            availableSpots.AddRange(availableSpotsinFloor2);
            return availableSpots;
        }

        public List<ParkingSpot> GetAvailableParkingSpotsPerFloor(ParkingFloor parkingFloor)
        {
            return parkingFloor.ParkingSpots.FindAll(spot => !spot.IsOccupied);
            
        }

        public Vehicle FindVehicle(Ticket ticket) { 
            var spot = Floor1.ParkingSpots.Find(spot => spot.ParkedVehicle == ticket.Vehicle);
            if (spot != null)
            {
                return spot.ParkedVehicle;
            }
            spot = Floor2.ParkingSpots.Find(spot => spot.ParkedVehicle == ticket.Vehicle);
            if (spot != null)
            {
                return spot.ParkedVehicle;
            }
            throw new Exception("Vehicle not found.");
        }



    }
}
