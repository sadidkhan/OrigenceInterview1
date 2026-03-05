using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OrigenceInterview1
{
    public class ParkingService : IParkingService
    {
        public ParkingFloor Floor1 { get; }
        public ParkingFloor Floor2 { get; }

        public ParkingService(IEnumerable<ParkingFloor> floors)
        {
            var list = floors.ToList();
            Floor1 = list.ElementAtOrDefault(0) ?? throw new ArgumentException("Missing floor 1");
            Floor2 = list.ElementAtOrDefault(1) ?? throw new ArgumentException("Missing floor 2");
        }

        public ParkingSpot AssignParkingSpotToVehicle(Vehicle vehicle, ParkingSpot parkingSpot) {
            if (parkingSpot.IsOccupied)
            {
                throw new Exception("Parking spot is already occupied.");
            }
            parkingSpot.IsOccupied = true;
            parkingSpot.ParkedVehicle = vehicle;
            return parkingSpot;

        }

        public ParkingSpot UnassignParkingSpotToVehicle(Vehicle vehicle, ParkingSpot parkingSpot)
        {
            parkingSpot.IsOccupied = true;
            parkingSpot.ParkedVehicle = vehicle;
            return parkingSpot;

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
