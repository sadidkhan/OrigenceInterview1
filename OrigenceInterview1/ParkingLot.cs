using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class ParkingLot
    {
        public ParkingFloor Floor1 { get; }
        public ParkingFloor Floor2 { get; }
        public ITicketService TicketService { get; }
        public IParkingService ParkingService { get; }
        public IReceiptService ReceiptService { get; }


        public ParkingLot(ITicketService ticketService, IParkingService parkingService, IReceiptService receiptService, IEnumerable<ParkingFloor> floors)
        {
            var list = floors.ToList();
            Floor1 = list[0];
            Floor2 = list[1];
            TicketService = ticketService;
            ParkingService = parkingService;
            ReceiptService = receiptService;
        }

        public List<ParkingSpot> GetAvailableParkingSpots()
        {
            var parkingSpots = ParkingService.GetAllAvailableParkingSpots();
            return parkingSpots;
        }

        public Ticket Park(Vehicle vehicle) { 

            var availableSpots = ParkingService.GetAllAvailableParkingSpots();

            if (availableSpots == null)
            {
                throw new Exception("No available parking spots.");
            }

            var availableSpot = availableSpots[0];
            var assignedSpot = ParkingService.AssignParkingSpotToVehicle(vehicle, availableSpot);
            var ticket = TicketService.GenerateTicket(vehicle, assignedSpot);
            return ticket;

        }

        public Receipt Leave(Ticket ticket) {
            try {
                var receipt = ReceiptService.GenerateReceipt(ticket);
                var vehicle = ParkingService.FindVehicle(ticket);
                var unassinedSpot = ParkingService.UnassignParkingSpotToVehicle(vehicle, ticket.ParkingSpot);

                return receipt;

            }
            catch (Exception e)
            {
                Console.WriteLine("System Error Happened");
                throw e;
            }

        }

    }
}
