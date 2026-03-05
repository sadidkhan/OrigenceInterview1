using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public class TicketService : ITicketService
    {
        Ticket ITicketService.GenerateTicket(Vehicle vehicle, ParkingSpot parkingSpot)
        {
            var ticcket = new Ticket
            {
                TicketNumber = new Random().Next(1000, 9999),
                Vehicle = vehicle,
                EntryTime = DateTime.Now,
                ParkingSpot = parkingSpot
            };
            return ticcket;
        }
    }
}
