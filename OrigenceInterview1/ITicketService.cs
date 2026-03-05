using System;
using System.Collections.Generic;
using System.Text;

namespace OrigenceInterview1
{
    public interface ITicketService
    {
        public Ticket GenerateTicket(Vehicle vehicle, ParkingSpot parkingSpot);
    }
}
