using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public interface IParkingService
    {
        public List<ParkingSpot> GetAvailableParkingSpotsPerFloor(ParkingFloor parkingFloor);
        public List<ParkingSpot> GetAllAvailableParkingSpots();
        public Vehicle FindVehicle(Ticket ticket);
        public ParkingSpot AssignParkingSpotToVehicle(Vehicle vehicle, ParkingSpot parkingSpot);
        public ParkingSpot UnassignParkingSpotToVehicle(Vehicle vehicle, ParkingSpot parkingSpot);
    }
}
