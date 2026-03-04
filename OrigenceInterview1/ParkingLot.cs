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
        private readonly IReceiptService ReceiptService;


        public ParkingLot(ITicketService ticketService, IParkingService parkingService, IReceiptService receiptService) {

            Floor1 = new ParkingFloor(1);
            Floor2 = new ParkingFloor(2);
            TicketService = ticketService;
            ParkingService = parkingService;
            ReceiptService = receiptService;
        }

        public Ticket Park(Vehicle vehicle) { 

            var availableSpots = ParkingService.GetAllAvailableParkingSpots();

            if (availableSpots == null)
            {
                throw new Exception("No available parking spots.");
            }

            var availableSpot = availableSpots[0];
            var ticket = TicketService.GenerateTicket(vehicle);
            availableSpot.IsOccupied = true;
            availableSpot.ParkedVehicle = vehicle;
            return ticket;

        }

        public Receipt Leave(Ticket ticket) {
            try {
                var vehicle = ParkingService.FindVehicle(ticket);
                var spot = ticket.ParkingSpot;
                spot.IsOccupied = false;
                spot.ParkedVehicle = null;

                var receipt = ReceiptService.GenerateReceipt(ticket);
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
